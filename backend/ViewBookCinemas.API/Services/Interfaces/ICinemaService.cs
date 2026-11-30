
using ViewBookCinemas.API.Models.DTOs.Cinema;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface ICinemaService
    {
        Task<List<CinemaResponseDto>> GetAllCinemasAsync(
            string? keyword = null
        );

        Task<CinemaResponseDto?> GetCinemaByIdAsync(int cinemaId);

        Task<bool> IsCinemaNameExistsAsync(
            string cinemaName,
            int? excludeCinemaId = null
        );

        Task<bool> IsCinemaInUseAsync(int cinemaId);

        Task<CinemaResponseDto> CreateCinemaAsync(
            CinemaRequestDto request
        );

        Task<CinemaResponseDto?> UpdateCinemaAsync(
            int cinemaId,
            CinemaRequestDto request
        );

        Task<bool> DeleteCinemaAsync(int cinemaId);
    }
}
