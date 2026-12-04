
using ViewBookCinemas.API.Models.DTOs.Booking;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IBookingService
    {
        Task<List<BookingResponseDto>> GetAllBookingsAsync(
            int? userId = null,
            string? bookingCode = null,
            string? bookingStatus = null,
            string? paymentStatus = null,
            DateTime? fromDate = null,
            DateTime? toDate = null
        );

        Task<BookingDetailDto?> GetBookingByIdAsync(
            int bookingId
        );

        Task<BookingStatisticsDto> GetBookingStatisticsAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null
        );
    }
}
