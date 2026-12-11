
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Product;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<ProductResponseDto> BuildQuery()
        {
            return
                from product in _context.Set<Product>().AsNoTracking()
                join category in _context.ProductCategories.AsNoTracking()
                    on product.CategoryId equals category.CategoryId
                select new ProductResponseDto
                {
                    ProductId = product.ProductId,
                    CategoryId = product.CategoryId,
                    CategoryName = category.CategoryName,
                    ProductName = product.ProductName,
                    Description = product.Description,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    StockQuantity = product.StockQuantity,
                    Status = product.Status,
                    CreatedAt = product.CreatedAt,
                    UpdatedAt = product.UpdatedAt
                };
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync(
            string? keyword,
            int? categoryId,
            string? status)
        {
            var query = BuildQuery();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var search = keyword.Trim();

                query = query.Where(product =>
                    product.ProductName.Contains(search) ||
                    (product.Description != null &&
                     product.Description.Contains(search)) ||
                    product.CategoryName.Contains(search)
                );
            }

            if (categoryId.HasValue)
            {
                query = query.Where(product =>
                    product.CategoryId == categoryId.Value
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(product =>
                    product.Status == status
                );
            }

            return await query
                .OrderBy(product => product.ProductId)
                .ToListAsync();
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            return await BuildQuery()
                .FirstOrDefaultAsync(product =>
                    product.ProductId == id
                );
        }

        public async Task<ProductStatisticsDto> GetStatisticsAsync()
        {
            var query = _context.Set<Product>().AsNoTracking();

            return new ProductStatisticsDto
            {
                TotalProducts = await query.CountAsync(),

                ActiveProducts = await query.CountAsync(
                    product => product.Status == "Active"
                ),

                InactiveProducts = await query.CountAsync(
                    product => product.Status == "Inactive"
                ),

                TotalStockQuantity = await query
                    .Select(product => (int?)product.StockQuantity)
                    .SumAsync() ?? 0
            };
        }

        private async Task ValidateCategoryAsync(int categoryId)
        {
            var exists = await _context.ProductCategories
                .AnyAsync(category =>
                    category.CategoryId == categoryId
                );

            if (!exists)
            {
                throw new InvalidOperationException(
                    "Danh mục sản phẩm không tồn tại."
                );
            }
        }

        private static ProductResponseDto MapToResponse(
            Product product,
            string categoryName)
        {
            return new ProductResponseDto
            {
                ProductId = product.ProductId,
                CategoryId = product.CategoryId,
                CategoryName = categoryName,
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                StockQuantity = product.StockQuantity,
                Status = product.Status,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }

        public async Task<ProductResponseDto> CreateAsync(
            ProductRequestDto request)
        {
            await ValidateCategoryAsync(request.CategoryId);

            var product = new Product
            {
                CategoryId = request.CategoryId,
                ProductName = request.ProductName.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
                Price = request.Price,
                ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl)
                    ? null
                    : request.ImageUrl.Trim(),
                StockQuantity = request.StockQuantity,
                Status = request.Status,
                CreatedAt = DateTime.Now
            };

            _context.Set<Product>().Add(product);

            await _context.SaveChangesAsync();

            var categoryName = await _context.ProductCategories
                .Where(category =>
                    category.CategoryId == product.CategoryId
                )
                .Select(category => category.CategoryName)
                .FirstAsync();

            return MapToResponse(product, categoryName);
        }

        public async Task<ProductResponseDto?> UpdateAsync(
            int id,
            ProductRequestDto request)
        {
            var product = await _context.Set<Product>()
                .FirstOrDefaultAsync(item =>
                    item.ProductId == id
                );

            if (product == null)
            {
                return null;
            }

            await ValidateCategoryAsync(request.CategoryId);

            product.CategoryId = request.CategoryId;
            product.ProductName = request.ProductName.Trim();

            product.Description = string.IsNullOrWhiteSpace(
                request.Description)
                ? null
                : request.Description.Trim();

            product.Price = request.Price;

            product.ImageUrl = string.IsNullOrWhiteSpace(
                request.ImageUrl)
                ? null
                : request.ImageUrl.Trim();

            product.StockQuantity = request.StockQuantity;
            product.Status = request.Status;
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            var categoryName = await _context.ProductCategories
                .Where(category =>
                    category.CategoryId == product.CategoryId
                )
                .Select(category => category.CategoryName)
                .FirstAsync();

            return MapToResponse(product, categoryName);
        }

        public async Task<ProductResponseDto?> UpdateStatusAsync(
            int id,
            string status)
        {
            var product = await _context.Set<Product>()
                .FirstOrDefaultAsync(item =>
                    item.ProductId == id
                );

            if (product == null)
            {
                return null;
            }

            product.Status = status;
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            var categoryName = await _context.ProductCategories
                .Where(category =>
                    category.CategoryId == product.CategoryId
                )
                .Select(category => category.CategoryName)
                .FirstAsync();

            return MapToResponse(product, categoryName);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Set<Product>()
                .FirstOrDefaultAsync(item =>
                    item.ProductId == id
                );

            if (product == null)
            {
                return false;
            }

            var isUsedInBooking = await _context.BookingProducts
                .AnyAsync(item => item.ProductId == id);

            if (isUsedInBooking)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa sản phẩm \"{product.ProductName}\" vì đã được sử dụng trong lịch sử đặt vé. Hãy chuyển trạng thái sang Inactive."
                );
            }

            _context.Set<Product>().Remove(product);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException(
                    "Không thể xóa sản phẩm vì dữ liệu đang được sử dụng."
                );
            }
        }
    }
}
