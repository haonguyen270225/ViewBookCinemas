
namespace ViewBookCinemas.API.Models.DTOs.Booking
{
    public class BookingTicketDto
    {
        public int TicketId { get; set; }

        public int BookingSeatId { get; set; }

        public string TicketCode { get; set; } = string.Empty;

        public string? QRCode { get; set; }

        public DateTime IssuedAt { get; set; }

        public string TicketStatus { get; set; } = string.Empty;

        public DateTime? CheckedInAt { get; set; }
    }
}
