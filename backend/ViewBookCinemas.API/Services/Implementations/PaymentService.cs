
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

        // Get all payments with filters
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

            return payments
                .Select(MapToResponse)
                .ToList();
        }

        // Get payment by ID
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

            return MapToResponse(payment);
        }

        // Get payment statistics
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

        // Map Entity to Response DTO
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
                FailureReason = payment.FailureReason,
                CreatedAt = payment.CreatedAt,
                UpdatedAt = payment.UpdatedAt
            };
        }

        // Normalize payment status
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
