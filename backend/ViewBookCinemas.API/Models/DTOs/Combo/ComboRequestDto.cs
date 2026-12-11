using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Combo
{
    public class ComboRequestDto
    {
        [Required(ErrorMessage = "Tên combo không được để trống.")]
        [StringLength(150, ErrorMessage = "Tên combo không được vượt quá 150 ký tự.")]
        public string ComboName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
        public string? Description { get; set; }

        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Giá combo phải lớn hơn 0.")]
        public decimal Price { get; set; }

        [StringLength(500, ErrorMessage = "Đường dẫn hình ảnh không được vượt quá 500 ký tự.")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống.")]
        [RegularExpression("^(Active|Inactive)$",
            ErrorMessage = "Trạng thái chỉ được là Active hoặc Inactive.")]
        public string Status { get; set; } = "Active";

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}