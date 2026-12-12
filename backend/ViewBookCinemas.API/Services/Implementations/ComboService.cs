
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Combo;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class ComboService : IComboService
    {
        private readonly ApplicationDbContext _context;

        public ComboService(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<ComboResponseDto> BuildQuery()
        {
            return _context.Set<Combo>()
                .AsNoTracking()
                .Select(combo => new ComboResponseDto
                {
                    ComboId = combo.ComboId,
                    ComboName = combo.ComboName,
                    Description = combo.Description,
                    Price = combo.Price,
                    StockQuantity = combo.StockQuantity,
                    ImageUrl = combo.ImageUrl,
                    Status = combo.Status,
                    StartDate = combo.StartDate,
                    EndDate = combo.EndDate,
                    CreatedAt = combo.CreatedAt,
                    UpdatedAt = combo.UpdatedAt
                });
        }

        private static void ValidateDates(ComboRequestDto request)
        {
            if (request.StartDate.HasValue &&
                request.EndDate.HasValue &&
                request.EndDate.Value <= request.StartDate.Value)
            {
                throw new InvalidOperationException(
                    "Ngày kết thúc phải sau ngày bắt đầu."
                );
            }

            if (request.StockQuantity < 0)
            {
                throw new InvalidOperationException(
                    "Số lượng tồn kho phải là số nguyên không âm."
                );
            }
        }

        private static ComboResponseDto MapToResponse(Combo combo)
        {
            return new ComboResponseDto
            {
                ComboId = combo.ComboId,
                ComboName = combo.ComboName,
                Description = combo.Description,
                Price = combo.Price,
                StockQuantity = combo.StockQuantity,
                ImageUrl = combo.ImageUrl,
                Status = combo.Status,
                StartDate = combo.StartDate,
                EndDate = combo.EndDate,
                CreatedAt = combo.CreatedAt,
                UpdatedAt = combo.UpdatedAt
            };
        }

        public async Task<IEnumerable<ComboResponseDto>> GetAllAsync(
            string? keyword,
            string? status)
        {
            var query = BuildQuery();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var search = keyword.Trim();

                query = query.Where(combo =>
                    combo.ComboName.Contains(search) ||
                    (combo.Description != null &&
                     combo.Description.Contains(search))
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(combo => combo.Status == status);
            }

            return await query
                .OrderBy(combo => combo.ComboId)
                .ToListAsync();
        }

        public async Task<ComboResponseDto?> GetByIdAsync(int id)
        {
            return await BuildQuery()
                .FirstOrDefaultAsync(combo => combo.ComboId == id);
        }

        public async Task<ComboStatisticsDto> GetStatisticsAsync()
        {
            var query = _context.Set<Combo>().AsNoTracking();

            return new ComboStatisticsDto
            {
                TotalCombos = await query.CountAsync(),

                ActiveCombos = await query.CountAsync(
                    combo => combo.Status == "Active"
                ),

                InactiveCombos = await query.CountAsync(
                    combo => combo.Status == "Inactive"
                )
            };
        }

        public async Task<ComboResponseDto> CreateAsync(
            ComboRequestDto request)
        {
            ValidateDates(request);

            var combo = new Combo
            {
                ComboName = request.ComboName.Trim(),

                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),

                Price = request.Price,
                StockQuantity = request.StockQuantity,

                ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl)
                    ? null
                    : request.ImageUrl.Trim(),

                Status = request.Status,
                StartDate = request.StartDate,
                EndDate = request.EndDate,

                CreatedAt = DateTime.Now
            };

            _context.Set<Combo>().Add(combo);

            await _context.SaveChangesAsync();

            return MapToResponse(combo);
        }

        public async Task<ComboResponseDto?> UpdateAsync(
            int id,
            ComboRequestDto request)
        {
            var combo = await _context.Set<Combo>()
                .FirstOrDefaultAsync(item => item.ComboId == id);

            if (combo == null)
            {
                return null;
            }

            ValidateDates(request);

            combo.ComboName = request.ComboName.Trim();

            combo.Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();

            combo.Price = request.Price;
            combo.StockQuantity = request.StockQuantity;

            combo.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl)
                ? null
                : request.ImageUrl.Trim();

            combo.Status = request.Status;
            combo.StartDate = request.StartDate;
            combo.EndDate = request.EndDate;

            combo.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(combo);
        }

        public async Task<ComboResponseDto?> UpdateStatusAsync(
            int id,
            string status)
        {
            var combo = await _context.Set<Combo>()
                .FirstOrDefaultAsync(item => item.ComboId == id);

            if (combo == null)
            {
                return null;
            }

            combo.Status = status;
            combo.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(combo);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var combo = await _context.Set<Combo>()
                .FirstOrDefaultAsync(item => item.ComboId == id);

            if (combo == null)
            {
                return false;
            }

            var isUsed = await _context.BookingProducts
                .AnyAsync(item => item.ComboId == id);

            if (isUsed)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa combo \"{combo.ComboName}\" vì đã được sử dụng trong lịch sử đặt vé. Hãy chuyển trạng thái sang Inactive."
                );
            }

            _context.Set<Combo>().Remove(combo);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException(
                    "Không thể xóa combo vì dữ liệu đang được sử dụng."
                );
            }

            return true;
        }
    }
}
