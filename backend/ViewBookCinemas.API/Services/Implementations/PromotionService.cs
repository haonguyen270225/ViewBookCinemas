using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Promotion;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class PromotionService : IPromotionService
    {
        private readonly ApplicationDbContext _context;

        public PromotionService(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<PromotionResponseDto> BuildQuery()
        {
            return _context.Promotions
                .AsNoTracking()
                .Select(promotion => new PromotionResponseDto
                {
                    PromotionId = promotion.PromotionId,
                    PromotionCode = promotion.PromotionCode,
                    PromotionName = promotion.PromotionName,
                    Description = promotion.Description,
                    DiscountType = promotion.DiscountType,
                    DiscountValue = promotion.DiscountValue,
                    MaxDiscountAmount = promotion.MaxDiscountAmount,
                    MinOrderAmount = promotion.MinOrderAmount,
                    StartDate = promotion.StartDate,
                    EndDate = promotion.EndDate,
                    UsageLimit = promotion.UsageLimit,
                    UsedCount = promotion.UsedCount,
                    Status = promotion.Status,
                    CreatedAt = promotion.CreatedAt,
                    UpdatedAt = promotion.UpdatedAt
                });
        }

        private static PromotionResponseDto MapToResponse(
            Promotion promotion)
        {
            return new PromotionResponseDto
            {
                PromotionId = promotion.PromotionId,
                PromotionCode = promotion.PromotionCode,
                PromotionName = promotion.PromotionName,
                Description = promotion.Description,
                DiscountType = promotion.DiscountType,
                DiscountValue = promotion.DiscountValue,
                MaxDiscountAmount = promotion.MaxDiscountAmount,
                MinOrderAmount = promotion.MinOrderAmount,
                StartDate = promotion.StartDate,
                EndDate = promotion.EndDate,
                UsageLimit = promotion.UsageLimit,
                UsedCount = promotion.UsedCount,
                Status = promotion.Status,
                CreatedAt = promotion.CreatedAt,
                UpdatedAt = promotion.UpdatedAt
            };
        }

        private async Task ValidatePromotionAsync(
            PromotionRequestDto request,
            int? currentId = null)
        {
            var code = request.PromotionCode.Trim().ToUpperInvariant();

            var duplicatedCode = await _context.Promotions
                .AnyAsync(promotion =>
                    promotion.PromotionCode.ToUpper() == code &&
                    promotion.PromotionId != currentId
                );

            if (duplicatedCode)
            {
                throw new ArgumentException(
                    "Mã khuyến mãi đã tồn tại."
                );
            }

            if (request.EndDate <= request.StartDate)
            {
                throw new InvalidOperationException(
                    "Ngày kết thúc phải sau ngày bắt đầu."
                );
            }

            if (request.DiscountType == "Percentage" &&
                request.DiscountValue > 100)
            {
                throw new InvalidOperationException(
                    "Mức giảm phần trăm không được vượt quá 100%."
                );
            }

            if (request.DiscountType == "FixedAmount" &&
                request.MaxDiscountAmount.HasValue)
            {
                throw new InvalidOperationException(
                    "Mức giảm tối đa chỉ áp dụng cho khuyến mãi theo phần trăm."
                );
            }

            if (request.UsageLimit.HasValue &&
                request.UsageLimit.Value <= 0)
            {
                throw new InvalidOperationException(
                    "Giới hạn lượt sử dụng phải lớn hơn 0 hoặc để trống."
                );
            }
        }

        public async Task<IEnumerable<PromotionResponseDto>> GetAllAsync(
            string? keyword,
            string? status,
            string? discountType)
        {
            var query = BuildQuery();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var search = keyword.Trim();

                query = query.Where(promotion =>
                    promotion.PromotionCode.Contains(search) ||
                    promotion.PromotionName.Contains(search) ||
                    (promotion.Description != null &&
                     promotion.Description.Contains(search))
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(promotion =>
                    promotion.Status == status
                );
            }

            if (!string.IsNullOrWhiteSpace(discountType))
            {
                query = query.Where(promotion =>
                    promotion.DiscountType == discountType
                );
            }

            return await query
                .OrderBy(promotion => promotion.PromotionId)
                .ToListAsync();
        }

        public async Task<PromotionResponseDto?> GetByIdAsync(int id)
        {
            return await BuildQuery()
                .FirstOrDefaultAsync(promotion =>
                    promotion.PromotionId == id
                );
        }

        public async Task<PromotionStatisticsDto> GetStatisticsAsync()
        {
            var query = _context.Promotions.AsNoTracking();

            return new PromotionStatisticsDto
            {
                TotalPromotions = await query.CountAsync(),

                ActivePromotions = await query.CountAsync(
                    promotion => promotion.Status == "Active"
                ),

                InactivePromotions = await query.CountAsync(
                    promotion => promotion.Status == "Inactive"
                ),

                TotalUsed = await query
                    .Select(promotion => (int?)promotion.UsedCount)
                    .SumAsync() ?? 0
            };
        }

        public async Task<PromotionResponseDto> CreateAsync(
            PromotionRequestDto request)
        {
            await ValidatePromotionAsync(request);

            var promotion = new Promotion
            {
                PromotionCode = request.PromotionCode.Trim().ToUpperInvariant(),
                PromotionName = request.PromotionName.Trim(),

                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),

                DiscountType = request.DiscountType,
                DiscountValue = request.DiscountValue,
                MaxDiscountAmount = request.MaxDiscountAmount,
                MinOrderAmount = request.MinOrderAmount,

                StartDate = request.StartDate,
                EndDate = request.EndDate,

                UsageLimit = request.UsageLimit,

                // Lượt sử dụng ban đầu luôn bằng 0.
                UsedCount = 0,

                Status = request.Status,
                CreatedAt = DateTime.Now
            };

            _context.Promotions.Add(promotion);

            await _context.SaveChangesAsync();

            return MapToResponse(promotion);
        }

        public async Task<PromotionResponseDto?> UpdateAsync(
            int id,
            PromotionRequestDto request)
        {
            var promotion = await _context.Promotions
                .FirstOrDefaultAsync(item =>
                    item.PromotionId == id
                );

            if (promotion == null)
            {
                return null;
            }

            await ValidatePromotionAsync(request, id);

            if (request.UsageLimit.HasValue &&
                request.UsageLimit.Value < promotion.UsedCount)
            {
                throw new InvalidOperationException(
                    $"Giới hạn lượt sử dụng không được nhỏ hơn {promotion.UsedCount} lượt đã sử dụng."
                );
            }

            promotion.PromotionCode =
                request.PromotionCode.Trim().ToUpperInvariant();

            promotion.PromotionName =
                request.PromotionName.Trim();

            promotion.Description =
                string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim();

            promotion.DiscountType = request.DiscountType;
            promotion.DiscountValue = request.DiscountValue;
            promotion.MaxDiscountAmount = request.MaxDiscountAmount;
            promotion.MinOrderAmount = request.MinOrderAmount;

            promotion.StartDate = request.StartDate;
            promotion.EndDate = request.EndDate;

            promotion.UsageLimit = request.UsageLimit;

            // Không thay đổi UsedCount khi cập nhật thông tin.
            promotion.Status = request.Status;
            promotion.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(promotion);
        }

        public async Task<PromotionResponseDto?> UpdateStatusAsync(
            int id,
            string status)
        {
            var promotion = await _context.Promotions
                .FirstOrDefaultAsync(item =>
                    item.PromotionId == id
                );

            if (promotion == null)
            {
                return null;
            }

            promotion.Status = status;
            promotion.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(promotion);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var promotion = await _context.Promotions
                .FirstOrDefaultAsync(item =>
                    item.PromotionId == id
                );

            if (promotion == null)
            {
                return false;
            }

            var hasBookingHistory = await _context.BookingPromotions
                .AnyAsync(item => item.PromotionId == id);

            if (hasBookingHistory || promotion.UsedCount > 0)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa khuyến mãi \"{promotion.PromotionCode}\" vì đã có lịch sử sử dụng. Hãy chuyển trạng thái sang Inactive."
                );
            }

            _context.Promotions.Remove(promotion);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException(
                    "Không thể xóa khuyến mãi vì dữ liệu đang được sử dụng."
                );
            }

            return true;
        }
    }
}