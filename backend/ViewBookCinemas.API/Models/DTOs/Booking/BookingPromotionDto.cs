
namespace ViewBookCinemas.API.Models.DTOs.Booking
{
    public class BookingPromotionDto
    {
        public int BookingPromotionId { get; set; }

        public int PromotionId { get; set; }

        public string PromotionCode { get; set; } = string.Empty;

        public string PromotionName { get; set; } = string.Empty;

        public decimal DiscountAmount { get; set; }

        public DateTime AppliedAt { get; set; }
    }
}
