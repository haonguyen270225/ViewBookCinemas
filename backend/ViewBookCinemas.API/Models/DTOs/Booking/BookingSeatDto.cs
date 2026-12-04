
namespace ViewBookCinemas.API.Models.DTOs.Booking
{
    public class BookingSeatDto
    {
        public int BookingSeatId { get; set; }

        public int ShowtimeSeatId { get; set; }

        public int SeatId { get; set; }

        public string SeatRow { get; set; } = string.Empty;

        public int SeatNumber { get; set; }

        public string SeatTypeName { get; set; } = string.Empty;

        public decimal TicketPrice { get; set; }

        public string SeatStatus { get; set; } = string.Empty;

        public int ShowtimeId { get; set; }

        public string MovieTitle { get; set; } = string.Empty;

        public string MovieVersion { get; set; } = string.Empty;

        public string CinemaName { get; set; } = string.Empty;

        public string RoomName { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public BookingTicketDto? Ticket { get; set; }
    }
}
