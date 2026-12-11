
namespace ViewBookCinemas.API.Models.DTOs.Product
{
    public class ProductStatisticsDto
    {
        public int TotalProducts { get; set; }

        public int ActiveProducts { get; set; }

        public int InactiveProducts { get; set; }

        public int TotalStockQuantity { get; set; }
    }
}
