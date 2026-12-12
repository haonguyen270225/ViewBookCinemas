
using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Combo
{
    public class ComboRequestDto
    {
        [Required(ErrorMessage = "Tên combo không được để trống.")]
        [StringLength(300, ErrorMessage = "Tên combo không được vượt quá 300 ký tự.")]
        public string ComboName { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự.")]
        public string? Description { get; set; }

        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Giá combo phải lớn hơn 0.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Số lượng tồn kho phải là số nguyên không âm.")]
        public int StockQuantity { get; set; } = 20;

        [StringLength(1000, ErrorMessage = "Đường dẫn hình ảnh không được vượt quá 1000 ký tự.")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống.")]
        [RegularExpression("^(Active|Inactive)$",
            ErrorMessage = "Trạng thái chỉ được là Active hoặc Inactive.")]
        public string Status { get; set; } = "Active";

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
