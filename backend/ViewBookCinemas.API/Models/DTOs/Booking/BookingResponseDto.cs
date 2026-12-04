
namespace ViewBookCinemas.API.Models.DTOs.Booking
{
    public class BookingResponseDto
    {
        public int BookingId { get; set; }

        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string BookingCode { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; }

        public decimal TicketAmount { get; set; }

        public decimal ProductAmount { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public string BookingStatus { get; set; } = string.Empty;

        public string PaymentStatus { get; set; } = string.Empty;

        public DateTime? ExpiredAt { get; set; }

        public DateTime? ConfirmedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int TotalSeats { get; set; }

        public int TotalProducts { get; set; }
    }
}
