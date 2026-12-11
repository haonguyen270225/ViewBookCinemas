
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.ProductCategory;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly ApplicationDbContext _context;

        public ProductCategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<int> CountProductsAsync(int categoryId)
        {
            return await _context.Database
                .SqlQuery<int>($"""
                    SELECT COUNT(*) AS [Value]
                    FROM dbo.Products
                    WHERE CategoryId = {categoryId}
                """)
                .SingleAsync();
        }

        private async Task<int> CountAllProductsAsync()
        {
            return await _context.Database
                .SqlQuery<int>($"""
                    SELECT COUNT(*) AS [Value]
                    FROM dbo.Products
                """)
                .SingleAsync();
        }

        private async Task<ProductCategoryResponseDto> MapToResponseAsync(
            ProductCategory category)
        {
            return new ProductCategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                Status = category.Status,
                ProductCount = await CountProductsAsync(category.CategoryId),
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }

        public async Task<IEnumerable<ProductCategoryResponseDto>> GetAllAsync(
            string? keyword,
            bool? status)
        {
            var query = _context.Set<ProductCategory>()
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var search = keyword.Trim();

                query = query.Where(category =>
                    category.CategoryName.Contains(search) ||
                    (category.Description != null &&
                     category.Description.Contains(search))
                );
            }

            if (status.HasValue)
            {
                query = query.Where(category =>
                    category.Status == status.Value
                );
            }

            var categories = await query
                .OrderBy(category => category.CategoryName)
                .ToListAsync();

            var results = new List<ProductCategoryResponseDto>();

            foreach (var category in categories)
            {
                results.Add(await MapToResponseAsync(category));
            }

            return results;
        }

        public async Task<ProductCategoryResponseDto?> GetByIdAsync(int id)
        {
            var category = await _context.Set<ProductCategory>()
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.CategoryId == id);

            if (category == null)
            {
                return null;
            }

            return await MapToResponseAsync(category);
        }

        public async Task<ProductCategoryStatisticsDto> GetStatisticsAsync()
        {
            var query = _context.Set<ProductCategory>()
                .AsNoTracking();

            return new ProductCategoryStatisticsDto
            {
                TotalCategories = await query.CountAsync(),

                ActiveCategories = await query.CountAsync(
                    category => category.Status
                ),

                InactiveCategories = await query.CountAsync(
                    category => !category.Status
                ),

                TotalProducts = await CountAllProductsAsync()
            };
        }

        public async Task<bool> IsCategoryNameExistsAsync(
            string categoryName,
            int? excludeCategoryId = null)
        {
            var normalizedName = categoryName.Trim();

            var query = _context.Set<ProductCategory>()
                .AsNoTracking()
                .Where(category =>
                    category.CategoryName == normalizedName
                );

            if (excludeCategoryId.HasValue)
            {
                query = query.Where(category =>
                    category.CategoryId != excludeCategoryId.Value
                );
            }

            return await query.AnyAsync();
        }

        public async Task<ProductCategoryResponseDto> CreateAsync(
            ProductCategoryRequestDto request)
        {
            var category = new ProductCategory
            {
                CategoryName = request.CategoryName.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
                Status = request.Status,
                CreatedAt = DateTime.Now
            };

            _context.Set<ProductCategory>().Add(category);

            await _context.SaveChangesAsync();

            return await MapToResponseAsync(category);
        }

        public async Task<ProductCategoryResponseDto?> UpdateAsync(
            int id,
            ProductCategoryRequestDto request)
        {
            var category = await _context.Set<ProductCategory>()
                .FirstOrDefaultAsync(item => item.CategoryId == id);

            if (category == null)
            {
                return null;
            }

            category.CategoryName = request.CategoryName.Trim();

            category.Description = string.IsNullOrWhiteSpace(
                request.Description)
                ? null
                : request.Description.Trim();

            category.Status = request.Status;
            category.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return await MapToResponseAsync(category);
        }

        public async Task<ProductCategoryResponseDto?> UpdateStatusAsync(
            int id,
            bool status)
        {
            var category = await _context.Set<ProductCategory>()
                .FirstOrDefaultAsync(item => item.CategoryId == id);

            if (category == null)
            {
                return null;
            }

            category.Status = status;
            category.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return await MapToResponseAsync(category);
        }

        public async Task<int> GetProductCountAsync(int categoryId)
        {
            return await CountProductsAsync(categoryId);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Set<ProductCategory>()
                .FirstOrDefaultAsync(item => item.CategoryId == id);

            if (category == null)
            {
                return false;
            }

            var productCount = await CountProductsAsync(id);

            if (productCount > 0)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa danh mục \"{category.CategoryName}\" vì đang có {productCount} sản phẩm sử dụng."
                );
            }

            _context.Set<ProductCategory>().Remove(category);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException(
                    "Không thể xóa danh mục vì dữ liệu đang được sử dụng."
                );
            }
        }
    }
}
