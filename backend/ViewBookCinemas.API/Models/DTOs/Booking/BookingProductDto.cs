
namespace ViewBookCinemas.API.Models.DTOs.Booking
{
    public class BookingProductDto
    {
        public int BookingProductId { get; set; }

        public int? ProductId { get; set; }

        public int? ComboId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
