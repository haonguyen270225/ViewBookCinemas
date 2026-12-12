
using System.Data;
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Booking;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class BookingCreationService : IBookingCreationService
    {
        private readonly ApplicationDbContext _context;

        public BookingCreationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BookingCreateResponseDto> CreateAsync(
            int userId,
            BookingCreateRequestDto request,
            CancellationToken cancellationToken = default
        )
        {
            ValidateRequest(request);

            var now = DateTime.Now;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    cancellationToken
                );

            // 1. Kiểm tra tài khoản

            var userExists = await _context.Users
                .AnyAsync(
                    user => user.UserId == userId &&
                            user.Status == "Active",
                    cancellationToken
                );

            if (!userExists)
            {
                throw new InvalidOperationException(
                    "Tài khoản không tồn tại hoặc đã bị khóa."
                );
            }

            // 2. Kiểm tra suất chiếu

            var showtime = await _context.Showtimes
                .FirstOrDefaultAsync(
                    item => item.ShowtimeId == request.ShowtimeId &&
                            item.Status == "Scheduled",
                    cancellationToken
                );

            if (showtime == null)
            {
                throw new InvalidOperationException(
                    "Suất chiếu không tồn tại hoặc không còn khả dụng."
                );
            }

            if (showtime.StartTime <= now)
            {
                throw new InvalidOperationException(
                    "Suất chiếu đã bắt đầu hoặc đã qua."
                );
            }

            var movieVersion = await _context.MovieVersions
                .FirstOrDefaultAsync(
                    item => item.MovieVersionId == showtime.MovieVersionId &&
                            item.Status,
                    cancellationToken
                );

            if (movieVersion == null)
            {
                throw new InvalidOperationException(
                    "Phiên bản phim của suất chiếu hiện không khả dụng."
                );
            }

            var room = await _context.CinemaRooms
                .FirstOrDefaultAsync(
                    item => item.RoomId == showtime.RoomId &&
                            item.Status == "Active",
                    cancellationToken
                );

            if (room == null)
            {
                throw new InvalidOperationException(
                    "Phòng chiếu không tồn tại hoặc đã ngừng hoạt động."
                );
            }

            var cinema = await _context.Cinemas
                .FirstOrDefaultAsync(
                    item => item.CinemaId == room.CinemaId &&
                            item.Status == "Active",
                    cancellationToken
                );

            if (cinema == null)
            {
                throw new InvalidOperationException(
                    "Rạp chiếu không tồn tại hoặc đã ngừng hoạt động."
                );
            }

            // 3. Kiểm tra ghế và tính giá vé từ database

            var selectedSeatIds = request.SeatIds
                .Distinct()
                .ToList();

            if (selectedSeatIds.Count != request.SeatIds.Count)
            {
                throw new ArgumentException(
                    "Danh sách ghế bị trùng."
                );
            }

            if (selectedSeatIds.Any(id => id <= 0))
            {
                throw new ArgumentException(
                    "Danh sách ghế không hợp lệ."
                );
            }

            var selectedSeats = await (
                from showtimeSeat in _context.ShowtimeSeats

                join seat in _context.Seats
                    on showtimeSeat.SeatId equals seat.SeatId

                join seatType in _context.SeatTypes
                    on seat.SeatTypeId equals seatType.SeatTypeId

                where showtimeSeat.ShowtimeId == showtime.ShowtimeId &&
                      selectedSeatIds.Contains(seat.SeatId)

                select new
                {
                    ShowtimeSeatId = showtimeSeat.ShowtimeSeatId,
                    showtimeSeat.SeatId,
                    showtimeSeat.SeatStatus,
                    showtimeSeat.HoldExpiredAt,

                    seat.RoomId,
                    seat.SeatRow,
                    seat.SeatNumber,
                    seat.Status,

                    seatType.SeatTypeName,
                    seatType.AdditionalPrice,
                    SeatTypeStatus = seatType.Status
                }
            ).ToListAsync(cancellationToken);

            if (selectedSeats.Count != selectedSeatIds.Count)
            {
                throw new InvalidOperationException(
                    "Một hoặc nhiều ghế không thuộc suất chiếu này."
                );
            }

            foreach (var seat in selectedSeats)
            {
                if (seat.RoomId != room.RoomId ||
                    seat.Status != "Active" ||
                    !seat.SeatTypeStatus)
                {
                    throw new InvalidOperationException(
                        $"Ghế {seat.SeatRow}{seat.SeatNumber} hiện không khả dụng."
                    );
                }

                var isAvailable =
                    seat.SeatStatus == "Available" ||
                    (
                        seat.SeatStatus == "Held" &&
                        seat.HoldExpiredAt.HasValue &&
                        seat.HoldExpiredAt.Value <= now
                    );

                if (!isAvailable)
                {
                    throw new InvalidOperationException(
                        $"Ghế {seat.SeatRow}{seat.SeatNumber} đã được đặt hoặc đang được giữ."
                    );
                }
            }

            var ticketAmount = selectedSeats.Sum(
                seat => showtime.BasePrice + seat.AdditionalPrice
            );

            // 4. Kiểm tra sản phẩm và tồn kho

            var productRequests = NormalizeItems(
                request.Products,
                "sản phẩm"
            );

            var selectedProducts = new List<(
                Product Product,
                int Quantity
            )>();

            foreach (var item in productRequests)
            {
                var product = await _context.Set<Product>()
                    .Include(product => product.Category)
                    .FirstOrDefaultAsync(
                        product => product.ProductId == item.Key,
                        cancellationToken
                    );

                if (product == null ||
                    product.Status != "Active" ||
                    product.Category == null ||
                    !product.Category.Status)
                {
                    throw new InvalidOperationException(
                        $"Sản phẩm ID {item.Key} không còn kinh doanh."
                    );
                }

                if (product.StockQuantity < item.Value)
                {
                    throw new InvalidOperationException(
                        $"Sản phẩm \"{product.ProductName}\" chỉ còn {product.StockQuantity} sản phẩm."
                    );
                }

                selectedProducts.Add((product, item.Value));
            }

            // 5. Kiểm tra Combo và tồn kho

            var comboRequests = NormalizeItems(
                request.Combos,
                "combo"
            );

            var selectedCombos = new List<(
                Combo Combo,
                int Quantity
            )>();

            foreach (var item in comboRequests)
            {
                var combo = await _context.Set<Combo>()
                    .FirstOrDefaultAsync(
                        combo => combo.ComboId == item.Key,
                        cancellationToken
                    );

                if (combo == null ||
                    combo.Status != "Active" ||
                    (combo.StartDate.HasValue &&
                     combo.StartDate.Value > now) ||
                    (combo.EndDate.HasValue &&
                     combo.EndDate.Value < now))
                {
                    throw new InvalidOperationException(
                        $"Combo ID {item.Key} không còn khả dụng."
                    );
                }

                if (combo.StockQuantity < item.Value)
                {
                    throw new InvalidOperationException(
                        $"Combo \"{combo.ComboName}\" chỉ còn {combo.StockQuantity} phần trong kho."
                    );
                }

                selectedCombos.Add((combo, item.Value));
            }

            // 6. Tính tiền sản phẩm và Combo

            var productAmount = selectedProducts.Sum(
                item => item.Product.Price * item.Quantity
            );

            var comboAmount = selectedCombos.Sum(
                item => item.Combo.Price * item.Quantity
            );

            var totalProductAmount = productAmount + comboAmount;

            var originalAmount = ticketAmount + totalProductAmount;

            if (originalAmount <= 0)
            {
                throw new InvalidOperationException(
                    "Tổng tiền đơn đặt vé không hợp lệ."
                );
            }

            // 7. Kiểm tra khuyến mãi

            Promotion? promotion = null;
            decimal discountAmount = 0;

            if (!string.IsNullOrWhiteSpace(request.PromotionCode))
            {
                var code = request.PromotionCode.Trim().ToUpperInvariant();

                promotion = await _context.Promotions
                    .FirstOrDefaultAsync(
                        item => item.PromotionCode == code,
                        cancellationToken
                    );

                if (promotion == null ||
                    promotion.Status != "Active" ||
                    promotion.StartDate > now ||
                    promotion.EndDate < now)
                {
                    throw new InvalidOperationException(
                        "Mã khuyến mãi không tồn tại hoặc đã hết hạn."
                    );
                }

                if (originalAmount < promotion.MinOrderAmount)
                {
                    throw new InvalidOperationException(
                        $"Đơn hàng phải đạt tối thiểu {promotion.MinOrderAmount:N0}đ để sử dụng mã này."
                    );
                }

                if (promotion.UsageLimit.HasValue &&
                    promotion.UsedCount >= promotion.UsageLimit.Value)
                {
                    throw new InvalidOperationException(
                        "Mã khuyến mãi đã hết lượt sử dụng."
                    );
                }

                if (promotion.DiscountType == "Percentage")
                {
                    discountAmount =
                        originalAmount * promotion.DiscountValue / 100;

                    if (promotion.MaxDiscountAmount.HasValue)
                    {
                        discountAmount = Math.Min(
                            discountAmount,
                            promotion.MaxDiscountAmount.Value
                        );
                    }
                }
                else if (promotion.DiscountType == "FixedAmount")
                {
                    discountAmount = promotion.DiscountValue;
                }
                else
                {
                    throw new InvalidOperationException(
                        "Loại khuyến mãi không hợp lệ."
                    );
                }

                discountAmount = Math.Round(
                    discountAmount,
                    2,
                    MidpointRounding.AwayFromZero
                );

                discountAmount = Math.Clamp(
                    discountAmount,
                    0,
                    originalAmount
                );
            }

            var totalAmount = originalAmount - discountAmount;

            // 8. Đối chiếu số tiền thanh toán mô phỏng

            if (request.PaymentAmount != totalAmount)
            {
                throw new InvalidOperationException(
                    "Số tiền thanh toán không khớp với tổng giá trị đơn hàng. Vui lòng tải lại thông tin và thử lại."
                );
            }

            // 9. Đặt ghế bằng cập nhật có điều kiện

            foreach (var seat in selectedSeats)
            {
                var affectedRows = await _context.ShowtimeSeats
                    .Where(item =>
                        item.ShowtimeSeatId == seat.ShowtimeSeatId &&
                        (
                            item.SeatStatus == "Available" ||
                            (
                                item.SeatStatus == "Held" &&
                                item.HoldExpiredAt.HasValue &&
                                item.HoldExpiredAt.Value <= now
                            )
                        )
                    )
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(
                                item => item.SeatStatus,
                                "Booked"
                            )
                            .SetProperty(
                                item => item.HoldExpiredAt,
                                (DateTime?)null
                            )
                            .SetProperty(
                                item => item.UpdatedAt,
                                now
                            ),
                        cancellationToken
                    );

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException(
                        "Một hoặc nhiều ghế vừa được khách hàng khác đặt. Vui lòng chọn lại."
                    );
                }
            }

            // 10. Trừ tồn kho sản phẩm bằng cập nhật có điều kiện

            foreach (var item in selectedProducts)
            {
                var affectedRows = await _context.Set<Product>()
                    .Where(product =>
                        product.ProductId == item.Product.ProductId &&
                        product.Status == "Active" &&
                        product.StockQuantity >= item.Quantity &&
                        product.Category != null &&
                        product.Category.Status
                    )
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(
                                product => product.StockQuantity,
                                product => product.StockQuantity - item.Quantity
                            )
                            .SetProperty(
                                product => product.UpdatedAt,
                                now
                            ),
                        cancellationToken
                    );

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException(
                        $"Sản phẩm \"{item.Product.ProductName}\" vừa hết hàng hoặc không đủ số lượng."
                    );
                }
            }

            // 11. Trừ tồn kho Combo bằng cập nhật có điều kiện

            foreach (var item in selectedCombos)
            {
                var affectedRows = await _context.Set<Combo>()
                    .Where(combo =>
                        combo.ComboId == item.Combo.ComboId &&
                        combo.Status == "Active" &&
                        combo.StockQuantity >= item.Quantity &&
                        (
                            !combo.StartDate.HasValue ||
                            combo.StartDate.Value <= now
                        ) &&
                        (
                            !combo.EndDate.HasValue ||
                            combo.EndDate.Value >= now
                        )
                    )
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(
                                combo => combo.StockQuantity,
                                combo => combo.StockQuantity - item.Quantity
                            )
                            .SetProperty(
                                combo => combo.UpdatedAt,
                                now
                            ),
                        cancellationToken
                    );

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException(
                        $"Combo \"{item.Combo.ComboName}\" vừa hết hàng hoặc không đủ số lượng."
                    );
                }
            }

            // 12. Cập nhật lượt sử dụng khuyến mãi

            if (promotion != null)
            {
                var affectedRows = await _context.Promotions
                    .Where(item =>
                        item.PromotionId == promotion.PromotionId &&
                        item.Status == "Active" &&
                        item.StartDate <= now &&
                        item.EndDate >= now &&
                        (
                            !item.UsageLimit.HasValue ||
                            item.UsedCount < item.UsageLimit.Value
                        )
                    )
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(
                                item => item.UsedCount,
                                item => item.UsedCount + 1
                            )
                            .SetProperty(
                                item => item.UpdatedAt,
                                now
                            ),
                        cancellationToken
                    );

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException(
                        "Khuyến mãi vừa hết lượt sử dụng. Vui lòng thử lại."
                    );
                }
            }

            // 13. Tạo booking

            var bookingCode =
                $"VBC-{now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            var booking = new Booking
            {
                UserId = userId,
                BookingCode = bookingCode,
                BookingDate = now,

                TicketAmount = ticketAmount,
                ProductAmount = totalProductAmount,
                DiscountAmount = discountAmount,
                TotalAmount = totalAmount,

                BookingStatus = "Confirmed",
                PaymentStatus = "Success",

                ConfirmedAt = now,
                CreatedAt = now
            };

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync(cancellationToken);

            // 14. Lưu ghế đã đặt

            var bookingSeats = selectedSeats
                .Select(seat => new BookingSeat
                {
                    BookingId = booking.BookingId,
                    ShowtimeSeatId = seat.ShowtimeSeatId,
                    TicketPrice = showtime.BasePrice +
                                  seat.AdditionalPrice,
                    CreatedAt = now
                })
                .ToList();

            _context.BookingSeats.AddRange(bookingSeats);

            // Lưu trước để lấy BookingSeatId cho từng vé.

            await _context.SaveChangesAsync(cancellationToken);

            // 15. Tạo vé tương ứng với từng ghế

            var tickets = bookingSeats
                .Select(bookingSeat =>
                {
                    var ticketCode =
                        $"VBC-TKT-{Guid.NewGuid().ToString("N")[..24].ToUpperInvariant()}";

                    return new Ticket
                    {
                        BookingSeatId = bookingSeat.BookingSeatId,
                        TicketCode = ticketCode,
                        QRCode = ticketCode,
                        IssuedAt = now,
                        TicketStatus = "Valid",
                        CreatedAt = now
                    };
                })
                .ToList();

            _context.Tickets.AddRange(tickets);

            // 16. Lưu sản phẩm đã chọn

            foreach (var item in selectedProducts)
            {
                _context.BookingProducts.Add(new BookingProduct
                {
                    BookingId = booking.BookingId,
                    ProductId = item.Product.ProductId,
                    ComboId = null,

                    ItemName = item.Product.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price,
                    TotalPrice = item.Product.Price * item.Quantity,

                    CreatedAt = now
                });
            }

            // 17. Lưu Combo đã chọn

            foreach (var item in selectedCombos)
            {
                _context.BookingProducts.Add(new BookingProduct
                {
                    BookingId = booking.BookingId,
                    ProductId = null,
                    ComboId = item.Combo.ComboId,

                    ItemName = item.Combo.ComboName,
                    Quantity = item.Quantity,
                    UnitPrice = item.Combo.Price,
                    TotalPrice = item.Combo.Price * item.Quantity,

                    CreatedAt = now
                });
            }

            // 18. Lưu khuyến mãi đã sử dụng

            if (promotion != null)
            {
                _context.BookingPromotions.Add(new BookingPromotion
                {
                    BookingId = booking.BookingId,
                    PromotionId = promotion.PromotionId,
                    DiscountAmount = discountAmount,
                    AppliedAt = now
                });
            }

            // 19. Lưu giao dịch thanh toán mô phỏng

            var paymentCode =
                $"VBC-PAY-{now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            _context.Payments.Add(new Payment
            {
                BookingId = booking.BookingId,
                PaymentCode = paymentCode,
                PaymentMethod = request.PaymentMethod,
                PaymentProvider = request.PaymentMethod == "MoMo"
                    ? "MoMo Simulation"
                    : "Card Simulation",
                TransactionCode =
                    $"SIM-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}",

                Amount = totalAmount,
                PaymentStatus = "Success",
                PaidAt = now,
                CreatedAt = now
            });

            // Lưu vé, sản phẩm, combo, khuyến mãi và thanh toán.

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new BookingCreateResponseDto
            {
                BookingId = booking.BookingId,
                BookingCode = booking.BookingCode,
                BookingDate = booking.BookingDate,

                BookingStatus = booking.BookingStatus,
                PaymentStatus = booking.PaymentStatus,
                PaymentMethod = request.PaymentMethod,

                TicketAmount = ticketAmount,
                ProductAmount = totalProductAmount,
                DiscountAmount = discountAmount,
                TotalAmount = totalAmount,

                PromotionCode = promotion?.PromotionCode
            };
        }

        private static void ValidateRequest(
            BookingCreateRequestDto request
        )
        {
            if (request.ShowtimeId <= 0)
            {
                throw new ArgumentException(
                    "Suất chiếu không hợp lệ."
                );
            }

            if (request.SeatIds == null ||
                request.SeatIds.Count == 0)
            {
                throw new ArgumentException(
                    "Vui lòng chọn ít nhất một ghế."
                );
            }

            if (request.PaymentMethod != "MoMo" &&
                request.PaymentMethod != "Card")
            {
                throw new ArgumentException(
                    "Phương thức thanh toán không hợp lệ."
                );
            }

            if (request.PaymentAmount <= 0)
            {
                throw new ArgumentException(
                    "Số tiền thanh toán phải lớn hơn 0."
                );
            }
        }

        private static Dictionary<int, int> NormalizeItems(
            List<BookingItemRequestDto>? items,
            string itemName
        )
        {
            var result = new Dictionary<int, int>();

            if (items == null)
            {
                return result;
            }

            foreach (var item in items)
            {
                if (item.Id <= 0 ||
                    item.Quantity <= 0 ||
                    item.Quantity > 999)
                {
                    throw new ArgumentException(
                        $"Thông tin {itemName} không hợp lệ."
                    );
                }

                if (result.ContainsKey(item.Id))
                {
                    throw new ArgumentException(
                        $"Danh sách {itemName} bị trùng ID."
                    );
                }

                result.Add(item.Id, item.Quantity);
            }

            return result;
        }
    }
}
