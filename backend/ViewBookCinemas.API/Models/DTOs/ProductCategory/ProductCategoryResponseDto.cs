
namespace ViewBookCinemas.API.Models.DTOs.ProductCategory
{
    public class ProductCategoryResponseDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool Status { get; set; }

        public int ProductCount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
