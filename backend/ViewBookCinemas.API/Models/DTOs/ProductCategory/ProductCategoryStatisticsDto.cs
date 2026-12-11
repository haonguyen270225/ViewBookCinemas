
namespace ViewBookCinemas.API.Models.DTOs.ProductCategory
{
    public class ProductCategoryStatisticsDto
    {
        public int TotalCategories { get; set; }

        public int ActiveCategories { get; set; }

        public int InactiveCategories { get; set; }

        public int TotalProducts { get; set; }
    }
}
