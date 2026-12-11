using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Promotion
{
    public class PromotionRequestDto
    {
        [Required(ErrorMessage = "Mã khuyến mãi không được để trống.")]
        [StringLength(50, ErrorMessage = "Mã khuyến mãi không được vượt quá 50 ký tự.")]
        [RegularExpression("^[A-Z0-9_-]+$",
            ErrorMessage = "Mã chỉ được chứa chữ in hoa, số, dấu gạch ngang hoặc gạch dưới.")]
        public string PromotionCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên chương trình không được để trống.")]
        [StringLength(200, ErrorMessage = "Tên chương trình không được vượt quá 200 ký tự.")]
        public string PromotionName { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự.")]
        public string? Description { get; set; }

        [Required]
        [RegularExpression("^(Percentage|FixedAmount)$",
            ErrorMessage = "Loại giảm giá chỉ được là Percentage hoặc FixedAmount.")]
        public string DiscountType { get; set; } = "Percentage";

        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Giá trị giảm phải lớn hơn 0.")]
        public decimal DiscountValue { get; set; }

        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Mức giảm tối đa phải lớn hơn 0.")]
        public decimal? MaxDiscountAmount { get; set; }

        [Range(typeof(decimal), "0", "99999999.99",
            ErrorMessage = "Giá trị đơn hàng tối thiểu không hợp lệ.")]
        public decimal MinOrderAmount { get; set; }

        [Required(ErrorMessage = "Ngày bắt đầu không được để trống.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Ngày kết thúc không được để trống.")]
        public DateTime EndDate { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Giới hạn lượt sử dụng phải lớn hơn 0 hoặc để trống nếu không giới hạn.")]
        public int? UsageLimit { get; set; }

        [Required]
        [RegularExpression("^(Active|Inactive)$",
            ErrorMessage = "Trạng thái chỉ được là Active hoặc Inactive.")]
        public string Status { get; set; } = "Active";
    }
}