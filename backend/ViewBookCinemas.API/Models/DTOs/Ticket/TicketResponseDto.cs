namespace ViewBookCinemas.API.Models.DTOs.Ticket
{
    public class TicketResponseDto
    {
        public int TicketId { get; set; }
        public int BookingSeatId { get; set; }
        public string TicketCode { get; set; } = string.Empty;
        public string? QRCode { get; set; }
        public DateTime IssuedAt { get; set; }
        public string TicketStatus { get; set; } = string.Empty;
        public DateTime? CheckedInAt { get; set; }

        public int BookingId { get; set; }
        public string BookingCode { get; set; } = string.Empty;

        public int ShowtimeId { get; set; }

        public string? PaymentMethod { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;

        public decimal TicketPrice { get; set; }

        public TicketMovieDto Movie { get; set; } = new();
        public TicketCinemaDto Cinema { get; set; } = new();
        public TicketRoomDto Room { get; set; } = new();
        public TicketShowtimeDto Showtime { get; set; } = new();
        public TicketSeatDto Seat { get; set; } = new();
    }

    public class TicketMovieDto
    {
        public int MovieId { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    public class TicketCinemaDto
    {
        public int CinemaId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class TicketRoomDto
    {
        public string RoomName { get; set; } = string.Empty;
    }

    public class TicketShowtimeDto
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string MovieVersion { get; set; } = string.Empty;
    }

    public class TicketSeatDto
    {
        public int SeatId { get; set; }
        public string SeatCode { get; set; } = string.Empty;
        public string SeatTypeName { get; set; } = string.Empty;
    }
}