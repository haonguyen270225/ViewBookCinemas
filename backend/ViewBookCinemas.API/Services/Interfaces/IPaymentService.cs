
using ViewBookCinemas.API.Models.DTOs.Payment;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<List<PaymentResponseDto>> GetAllPaymentsAsync(
            int? bookingId = null,
            string? paymentMethod = null,
            string? paymentStatus = null,
            DateTime? fromDate = null,
            DateTime? toDate = null
        );

        Task<PaymentResponseDto?> GetPaymentByIdAsync(
            int paymentId
        );

        Task<PaymentStatisticsDto> GetPaymentStatisticsAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null
        );
    }
}
