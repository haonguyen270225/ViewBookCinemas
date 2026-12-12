using ViewBookCinemas.API.Models.DTOs.Booking;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IBookingCreationService
    {
        Task<BookingCreateResponseDto> CreateAsync(
            int userId,
            BookingCreateRequestDto request,
            CancellationToken cancellationToken = default
        );
    }
}