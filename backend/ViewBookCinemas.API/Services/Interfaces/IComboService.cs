using ViewBookCinemas.API.Models.DTOs.Combo;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IComboService
    {
        Task<IEnumerable<ComboResponseDto>> GetAllAsync(
            string? keyword,
            string? status
        );

        Task<ComboResponseDto?> GetByIdAsync(int id);

        Task<ComboStatisticsDto> GetStatisticsAsync();

        Task<ComboResponseDto> CreateAsync(ComboRequestDto request);

        Task<ComboResponseDto?> UpdateAsync(
            int id,
            ComboRequestDto request
        );

        Task<ComboResponseDto?> UpdateStatusAsync(
            int id,
            string status
        );

        Task<bool> DeleteAsync(int id);
    }
}