
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Payment;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;

        public PaymentService(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/payments
        // Lấy danh sách giao dịch và thông tin phục vụ Báo Cáo.
        public async Task<List<PaymentResponseDto>> GetAllPaymentsAsync(
            int? bookingId = null,
            string? paymentMethod = null,
            string? paymentStatus = null,
            DateTime? fromDate = null,
            DateTime? toDate = null
        )
        {
            var query = _context.Set<Payment>()
                .AsNoTracking()
                .AsQueryable();

            if (bookingId.HasValue)
            {
                query = query.Where(payment =>
                    payment.BookingId == bookingId.Value
                );
            }

            if (!string.IsNullOrWhiteSpace(paymentMethod))
            {
                var method = paymentMethod.Trim();

                query = query.Where(payment =>
                    payment.PaymentMethod == method
                );
            }

            if (!string.IsNullOrWhiteSpace(paymentStatus))
            {
                var status = NormalizeStatus(paymentStatus);

                query = query.Where(payment =>
                    payment.PaymentStatus == status
                );
            }

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;

                query = query.Where(payment =>
                    payment.CreatedAt >= startDate
                );
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);

                query = query.Where(payment =>
                    payment.CreatedAt < endDate
                );
            }

            var payments = await query
                .OrderByDescending(payment => payment.CreatedAt)
                .ThenByDescending(payment => payment.PaymentId)
                .ToListAsync();

            return await EnrichPaymentInformationAsync(payments);
        }

        // GET: api/payments/{paymentId}
        public async Task<PaymentResponseDto?> GetPaymentByIdAsync(
            int paymentId
        )
        {
            var payment = await _context.Set<Payment>()
                .AsNoTracking()
                .FirstOrDefaultAsync(item =>
                    item.PaymentId == paymentId
                );

            if (payment == null)
            {
                return null;
            }

            var results = await EnrichPaymentInformationAsync(
                new List<Payment> { payment }
            );

            return results.FirstOrDefault();
        }

        // GET: api/payments/statistics
        public async Task<PaymentStatisticsDto> GetPaymentStatisticsAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null
        )
        {
            var query = _context.Set<Payment>()
                .AsNoTracking()
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;

                query = query.Where(payment =>
                    payment.CreatedAt >= startDate
                );
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);

                query = query.Where(payment =>
                    payment.CreatedAt < endDate
                );
            }

            var statistics = await query
                .GroupBy(payment => 1)
                .Select(group => new PaymentStatisticsDto
                {
                    TotalTransactions = group.Count(),

                    SuccessCount = group.Count(payment =>
                        payment.PaymentStatus == "Success"
                    ),

                    FailedCount = group.Count(payment =>
                        payment.PaymentStatus == "Failed"
                    ),

                    PendingCount = group.Count(payment =>
                        payment.PaymentStatus == "Pending"
                    ),

                    TotalAmount = group.Sum(payment =>
                        payment.Amount
                    ),

                    SuccessAmount = group
                        .Where(payment =>
                            payment.PaymentStatus == "Success"
                        )
                        .Sum(payment => payment.Amount)
                })
                .FirstOrDefaultAsync();

            return statistics ?? new PaymentStatisticsDto();
        }

        // Bổ sung thông tin Booking, Movie, Cinema và số ghế.
        private async Task<List<PaymentResponseDto>>
            EnrichPaymentInformationAsync(List<Payment> payments)
        {
            if (payments.Count == 0)
            {
                return new List<PaymentResponseDto>();
            }

            var bookingIds = payments
                .Select(payment => payment.BookingId)
                .Distinct()
                .ToList();

            // Lấy thông tin đơn đặt vé.
            var bookings = await _context.Bookings
                .AsNoTracking()
                .Where(booking =>
                    bookingIds.Contains(booking.BookingId)
                )
                .Select(booking => new
                {
                    booking.BookingId,
                    booking.BookingCode,
                    booking.BookingStatus
                })
                .ToListAsync();

            var bookingLookup = bookings.ToDictionary(
                booking => booking.BookingId
            );

            // Đếm số ghế trực tiếp từ BookingSeats.
            var seatCounts = await _context.BookingSeats
                .AsNoTracking()
                .Where(seat =>
                    bookingIds.Contains(seat.BookingId)
                )
                .GroupBy(seat => seat.BookingId)
                .Select(group => new
                {
                    BookingId = group.Key,
                    TotalSeats = group.Count()
                })
                .ToListAsync();

            var seatCountLookup = seatCounts.ToDictionary(
                item => item.BookingId,
                item => item.TotalSeats
            );

            // Lấy tên phim và rạp theo các ghế đã đặt.
            var seatInformations = await (
                from bookingSeat in _context.BookingSeats.AsNoTracking()

                join showtimeSeat in _context.ShowtimeSeats.AsNoTracking()
                    on bookingSeat.ShowtimeSeatId
                    equals showtimeSeat.ShowtimeSeatId

                join showtime in _context.Showtimes.AsNoTracking()
                    on showtimeSeat.ShowtimeId
                    equals showtime.ShowtimeId

                join movieVersion in _context.MovieVersions.AsNoTracking()
                    on showtime.MovieVersionId
                    equals movieVersion.MovieVersionId

                join movie in _context.Movies.AsNoTracking()
                    on movieVersion.MovieId
                    equals movie.MovieId

                join room in _context.CinemaRooms.AsNoTracking()
                    on showtime.RoomId
                    equals room.RoomId

                join cinema in _context.Cinemas.AsNoTracking()
                    on room.CinemaId
                    equals cinema.CinemaId

                where bookingIds.Contains(bookingSeat.BookingId)

                select new
                {
                    bookingSeat.BookingId,
                    MovieTitle = movie.Title,
                    CinemaName = cinema.CinemaName
                }
            ).ToListAsync();

            var informationLookup = seatInformations
                .GroupBy(item => item.BookingId)
                .ToDictionary(
                    group => group.Key,
                    group => new
                    {
                        MovieTitle = group
                            .Select(item => item.MovieTitle)
                            .FirstOrDefault() ?? "Chưa xác định",

                        CinemaName = group
                            .Select(item => item.CinemaName)
                            .FirstOrDefault() ?? "Chưa xác định"
                    }
                );

            // Kết hợp dữ liệu thanh toán và dữ liệu đơn đặt vé.
            var results = new List<PaymentResponseDto>();

            foreach (var payment in payments)
            {
                var dto = MapToResponse(payment);

                dto.PaymentDate = payment.PaidAt ?? payment.CreatedAt;

                if (bookingLookup.TryGetValue(
                    payment.BookingId,
                    out var booking
                ))
                {
                    dto.BookingCode = booking.BookingCode;
                    dto.BookingStatus = booking.BookingStatus;
                }

                if (seatCountLookup.TryGetValue(
                    payment.BookingId,
                    out var totalSeats
                ))
                {
                    dto.TotalSeats = totalSeats;
                }

                if (informationLookup.TryGetValue(
                    payment.BookingId,
                    out var information
                ))
                {
                    dto.MovieTitle = information.MovieTitle;
                    dto.CinemaName = information.CinemaName;
                }

                results.Add(dto);
            }

            return results;
        }

        // Map Payment Entity sang DTO.
        private static PaymentResponseDto MapToResponse(
            Payment payment
        )
        {
            return new PaymentResponseDto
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
                PaymentDate = payment.PaidAt ?? payment.CreatedAt,
                FailureReason = payment.FailureReason,
                CreatedAt = payment.CreatedAt,
                UpdatedAt = payment.UpdatedAt
            };
        }

        // Chuẩn hóa trạng thái thanh toán.
        private static string NormalizeStatus(string status)
        {
            return status.Trim().ToLowerInvariant() switch
            {
                "success" => "Success",
                "failed" => "Failed",
                "pending" => "Pending",
                _ => status.Trim()
            };
        }
    }
}
