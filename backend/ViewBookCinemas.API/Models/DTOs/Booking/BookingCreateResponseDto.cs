namespace ViewBookCinemas.API.Models.DTOs.Booking
{
    public class BookingCreateResponseDto
    {
        public int BookingId { get; set; }

        public string BookingCode { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; }

        public string BookingStatus { get; set; } = string.Empty;

        public string PaymentStatus { get; set; } = string.Empty;

        public string PaymentMethod { get; set; } = string.Empty;

        public decimal TicketAmount { get; set; }

        public decimal ProductAmount { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public string? PromotionCode { get; set; }
    }
}