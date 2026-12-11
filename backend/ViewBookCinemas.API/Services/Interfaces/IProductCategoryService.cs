
using ViewBookCinemas.API.Models.DTOs.ProductCategory;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IProductCategoryService
    {
        Task<IEnumerable<ProductCategoryResponseDto>> GetAllAsync(
            string? keyword,
            bool? status
        );

        Task<ProductCategoryResponseDto?> GetByIdAsync(int id);

        Task<ProductCategoryStatisticsDto> GetStatisticsAsync();

        Task<ProductCategoryResponseDto> CreateAsync(
            ProductCategoryRequestDto request
        );

        Task<ProductCategoryResponseDto?> UpdateAsync(
            int id,
            ProductCategoryRequestDto request
        );

        Task<ProductCategoryResponseDto?> UpdateStatusAsync(
            int id,
            bool status
        );

        Task<bool> DeleteAsync(int id);

        Task<bool> IsCategoryNameExistsAsync(
            string categoryName,
            int? excludeCategoryId = null
        );

        Task<int> GetProductCountAsync(int categoryId);
    }
}
