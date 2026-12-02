
using ViewBookCinemas.API.Models.DTOs.Showtime;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IShowtimeService
    {
        Task<List<ShowtimeResponseDto>> GetAllShowtimesAsync(
            int? movieId = null,
            int? cinemaId = null,
            int? roomId = null,
            DateTime? date = null,
            string? status = null
        );

        Task<ShowtimeResponseDto?> GetShowtimeByIdAsync(
            int showtimeId
        );

        Task<ShowtimeResponseDto> CreateShowtimeAsync(
            ShowtimeRequestDto request
        );

        Task<ShowtimeResponseDto?> UpdateShowtimeAsync(
            int showtimeId,
            ShowtimeRequestDto request
        );

        Task<bool> DeleteShowtimeAsync(
            int showtimeId
        );
    }
}
