using ViewBookCinemas.API.Models.DTOs.Promotion;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IPromotionService
    {
        Task<IEnumerable<PromotionResponseDto>> GetAllAsync(
            string? keyword,
            string? status,
            string? discountType
        );

        Task<PromotionResponseDto?> GetByIdAsync(int id);

        Task<PromotionStatisticsDto> GetStatisticsAsync();

        Task<PromotionResponseDto> CreateAsync(
            PromotionRequestDto request
        );

        Task<PromotionResponseDto?> UpdateAsync(
            int id,
            PromotionRequestDto request
        );

        Task<PromotionResponseDto?> UpdateStatusAsync(
            int id,
            string status
        );

        Task<bool> DeleteAsync(int id);
    }
}