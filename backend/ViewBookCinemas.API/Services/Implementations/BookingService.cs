
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Booking;
using ViewBookCinemas.API.Models.DTOs.Payment;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all bookings with filters
        public async Task<List<BookingResponseDto>> GetAllBookingsAsync(
            int? userId = null,
            string? bookingCode = null,
            string? bookingStatus = null,
            string? paymentStatus = null,
            DateTime? fromDate = null,
            DateTime? toDate = null
        )
        {
            var query = _context.Bookings
                .AsNoTracking()
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(booking =>
                    booking.UserId == userId.Value
                );
            }

            if (!string.IsNullOrWhiteSpace(bookingCode))
            {
                var code = bookingCode.Trim();

                query = query.Where(booking =>
                    booking.BookingCode.Contains(code)
                );
            }

            if (!string.IsNullOrWhiteSpace(bookingStatus))
            {
                var status = NormalizeStatus(bookingStatus);

                query = query.Where(booking =>
                    booking.BookingStatus == status
                );
            }

            if (!string.IsNullOrWhiteSpace(paymentStatus))
            {
                var status = NormalizeStatus(paymentStatus);

                query = query.Where(booking =>
                    booking.PaymentStatus == status
                );
            }

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;

                query = query.Where(booking =>
                    booking.BookingDate >= startDate
                );
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);

                query = query.Where(booking =>
                    booking.BookingDate < endDate
                );
            }

            var bookings = await (
                from booking in query
                join user in _context.Users.AsNoTracking()
                    on booking.UserId equals user.UserId
                orderby booking.BookingDate descending,
                        booking.BookingId descending
                select new BookingResponseDto
                {
                    BookingId = booking.BookingId,
                    UserId = booking.UserId,

                    Username = user.Username,
                    FullName = user.FullName,
                    Email = user.Email,

                    BookingCode = booking.BookingCode,
                    BookingDate = booking.BookingDate,

                    TicketAmount = booking.TicketAmount,
                    ProductAmount = booking.ProductAmount,
                    DiscountAmount = booking.DiscountAmount,
                    TotalAmount = booking.TotalAmount,

                    BookingStatus = booking.BookingStatus,
                    PaymentStatus = booking.PaymentStatus,

                    ExpiredAt = booking.ExpiredAt,
                    ConfirmedAt = booking.ConfirmedAt,

                    CreatedAt = booking.CreatedAt,
                    UpdatedAt = booking.UpdatedAt,

                    TotalSeats = _context.BookingSeats.Count(item =>
                        item.BookingId == booking.BookingId
                    ),

                    TotalProducts = _context.BookingProducts
                        .Where(item =>
                            item.BookingId == booking.BookingId
                        )
                        .Select(item => (int?)item.Quantity)
                        .Sum() ?? 0
                }
            ).ToListAsync();

            return bookings;
        }

        // Get booking detail
        public async Task<BookingDetailDto?> GetBookingByIdAsync(
            int bookingId
        )
        {
            var booking = await (
                from item in _context.Bookings.AsNoTracking()
                join user in _context.Users.AsNoTracking()
                    on item.UserId equals user.UserId
                where item.BookingId == bookingId
                select new BookingDetailDto
                {
                    BookingId = item.BookingId,
                    UserId = item.UserId,

                    Username = user.Username,
                    FullName = user.FullName,
                    Email = user.Email,

                    BookingCode = item.BookingCode,
                    BookingDate = item.BookingDate,

                    TicketAmount = item.TicketAmount,
                    ProductAmount = item.ProductAmount,
                    DiscountAmount = item.DiscountAmount,
                    TotalAmount = item.TotalAmount,

                    BookingStatus = item.BookingStatus,
                    PaymentStatus = item.PaymentStatus,

                    ExpiredAt = item.ExpiredAt,
                    ConfirmedAt = item.ConfirmedAt,

                    CreatedAt = item.CreatedAt,
                    UpdatedAt = item.UpdatedAt,

                    TotalSeats = _context.BookingSeats.Count(seat =>
                        seat.BookingId == item.BookingId
                    ),

                    TotalProducts = _context.BookingProducts
                        .Where(product =>
                            product.BookingId == item.BookingId
                        )
                        .Select(product => (int?)product.Quantity)
                        .Sum() ?? 0
                }
            ).FirstOrDefaultAsync();

            if (booking == null)
            {
                return null;
            }

            // Booking seats and showtime information
            booking.Seats = await (
                from bookingSeat in _context.BookingSeats.AsNoTracking()

                join showtimeSeat in _context.ShowtimeSeats.AsNoTracking()
                    on bookingSeat.ShowtimeSeatId
                    equals showtimeSeat.ShowtimeSeatId

                join seat in _context.Seats.AsNoTracking()
                    on showtimeSeat.SeatId equals seat.SeatId

                join seatType in _context.SeatTypes.AsNoTracking()
                    on seat.SeatTypeId equals seatType.SeatTypeId

                join showtime in _context.Showtimes.AsNoTracking()
                    on showtimeSeat.ShowtimeId equals showtime.ShowtimeId

                join movieVersion in _context.MovieVersions.AsNoTracking()
                    on showtime.MovieVersionId
                    equals movieVersion.MovieVersionId

                join movie in _context.Movies.AsNoTracking()
                    on movieVersion.MovieId equals movie.MovieId

                join room in _context.CinemaRooms.AsNoTracking()
                    on showtime.RoomId equals room.RoomId

                join cinema in _context.Cinemas.AsNoTracking()
                    on room.CinemaId equals cinema.CinemaId

                where bookingSeat.BookingId == bookingId

                orderby seat.SeatRow, seat.SeatNumber

                select new BookingSeatDto
                {
                    BookingSeatId = bookingSeat.BookingSeatId,

                    ShowtimeSeatId = showtimeSeat.ShowtimeSeatId,
                    SeatId = seat.SeatId,

                    SeatRow = seat.SeatRow,
                    SeatNumber = seat.SeatNumber,
                    SeatTypeName = seatType.SeatTypeName,

                    TicketPrice = bookingSeat.TicketPrice,
                    SeatStatus = showtimeSeat.SeatStatus,

                    ShowtimeId = showtime.ShowtimeId,

                    MovieTitle = movie.Title,
                    MovieVersion = movieVersion.VersionName,

                    CinemaName = cinema.CinemaName,
                    RoomName = room.RoomName,

                    StartTime = showtime.StartTime,
                    EndTime = showtime.EndTime,

                    Ticket = _context.Tickets
                        .AsNoTracking()
                        .Where(ticket =>
                            ticket.BookingSeatId ==
                            bookingSeat.BookingSeatId
                        )
                        .Select(ticket => new BookingTicketDto
                        {
                            TicketId = ticket.TicketId,
                            BookingSeatId = ticket.BookingSeatId,
                            TicketCode = ticket.TicketCode,
                            QRCode = ticket.QRCode,
                            IssuedAt = ticket.IssuedAt,
                            TicketStatus = ticket.TicketStatus,
                            CheckedInAt = ticket.CheckedInAt
                        })
                        .FirstOrDefault()
                }
            ).ToListAsync();

            // Booking products
            booking.Products = await _context.BookingProducts
                .AsNoTracking()
                .Where(item => item.BookingId == bookingId)
                .OrderBy(item => item.BookingProductId)
                .Select(item => new BookingProductDto
                {
                    BookingProductId = item.BookingProductId,
                    ProductId = item.ProductId,
                    ComboId = item.ComboId,
                    ItemName = item.ItemName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice,
                    CreatedAt = item.CreatedAt
                })
                .ToListAsync();

            // Booking promotions
            booking.Promotions = await (
                from bookingPromotion in _context.BookingPromotions
                    .AsNoTracking()

                join promotion in _context.Promotions.AsNoTracking()
                    on bookingPromotion.PromotionId
                    equals promotion.PromotionId

                where bookingPromotion.BookingId == bookingId

                select new BookingPromotionDto
                {
                    BookingPromotionId =
                        bookingPromotion.BookingPromotionId,

                    PromotionId = promotion.PromotionId,
                    PromotionCode = promotion.PromotionCode,
                    PromotionName = promotion.PromotionName,

                    DiscountAmount = bookingPromotion.DiscountAmount,
                    AppliedAt = bookingPromotion.AppliedAt
                }
            ).ToListAsync();

            // Booking payments
            booking.Payments = await _context.Payments
                .AsNoTracking()
                .Where(payment => payment.BookingId == bookingId)
                .OrderByDescending(payment => payment.CreatedAt)
                .Select(payment => new PaymentResponseDto
                {
                    PaymentId = payment.PaymentId,
                    BookingId = payment.BookingId,
                    PaymentCode = payment.PaymentCode,
                    PaymentMethod = payment.PaymentMethod,
                    PaymentProvider = payment.PaymentProvider,
                    TransactionCode = payment.TransactionCode,
                    Amount = payment.Amount,
                    PaymentStatus = payment.PaymentStatus,
                    PaidAt = payment.PaidAt,
                    FailureReason = payment.FailureReason,
                    CreatedAt = payment.CreatedAt,
                    UpdatedAt = payment.UpdatedAt
                })
                .ToListAsync();

            return booking;
        }

        // Get booking statistics
        public async Task<BookingStatisticsDto> GetBookingStatisticsAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null
        )
        {
            var query = _context.Bookings
                .AsNoTracking()
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;

                query = query.Where(booking =>
                    booking.BookingDate >= startDate
                );
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);

                query = query.Where(booking =>
                    booking.BookingDate < endDate
                );
            }

            var statistics = await query
                .GroupBy(booking => 1)
                .Select(group => new BookingStatisticsDto
                {
                    TotalBookings = group.Count(),

                    PendingCount = group.Count(booking =>
                        booking.BookingStatus == "Pending"
                    ),

                    ConfirmedCount = group.Count(booking =>
                        booking.BookingStatus == "Confirmed"
                    ),

                    CancelledCount = group.Count(booking =>
                        booking.BookingStatus == "Cancelled"
                    ),

                    ExpiredCount = group.Count(booking =>
                        booking.BookingStatus == "Expired"
                    ),

                    TotalRevenue = group
                        .Where(booking =>
                            booking.PaymentStatus == "Paid" ||
                            booking.PaymentStatus == "Success"
                        )
                        .Sum(booking => booking.TotalAmount),

                    TicketRevenue = group
                        .Where(booking =>
                            booking.PaymentStatus == "Paid" ||
                            booking.PaymentStatus == "Success"
                        )
                        .Sum(booking => booking.TicketAmount),

                    ProductRevenue = group
                        .Where(booking =>
                            booking.PaymentStatus == "Paid" ||
                            booking.PaymentStatus == "Success"
                        )
                        .Sum(booking => booking.ProductAmount),

                    TotalDiscount = group.Sum(booking =>
                        booking.DiscountAmount
                    )
                })
                .FirstOrDefaultAsync();

            return statistics ?? new BookingStatisticsDto();
        }

        // Normalize status input
        private static string NormalizeStatus(string status)
        {
            return status.Trim().ToLowerInvariant() switch
            {
                "pending" => "Pending",
                "confirmed" => "Confirmed",
                "cancelled" => "Cancelled",
                "canceled" => "Cancelled",
                "expired" => "Expired",
                "unpaid" => "Unpaid",
                "paid" => "Paid",
                "success" => "Success",
                "failed" => "Failed",
                _ => status.Trim()
            };
        }
    }
}
