
using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.ProductCategory
{
    public class ProductCategoryRequestDto
    {
        [Required(ErrorMessage = "Tên danh mục không được để trống.")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự.")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
        public string? Description { get; set; }

        public bool Status { get; set; } = true;
    }
}
