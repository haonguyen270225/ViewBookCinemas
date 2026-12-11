using ViewBookCinemas.API.Models.DTOs.Product;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllAsync(
            string? keyword,
            int? categoryId,
            string? status
        );

        Task<ProductResponseDto?> GetByIdAsync(int id);

        Task<ProductStatisticsDto> GetStatisticsAsync();

        Task<ProductResponseDto> CreateAsync(ProductRequestDto request);

        Task<ProductResponseDto?> UpdateAsync(
            int id,
            ProductRequestDto request
        );

        Task<ProductResponseDto?> UpdateStatusAsync(
            int id,
            string status
        );

        Task<bool> DeleteAsync(int id);
    }
}
