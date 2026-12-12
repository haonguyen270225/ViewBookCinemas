
namespace ViewBookCinemas.API.Models.DTOs.Seat
{
    public class SeatResponseDto
    {
        public int SeatId { get; set; }

        public int RoomId { get; set; }

        public int SeatTypeId { get; set; }

        public string SeatTypeName { get; set; } = string.Empty;

        public decimal AdditionalPrice { get; set; }

        public string SeatRow { get; set; } = string.Empty;

        public int SeatNumber { get; set; }

        public string SeatCode { get; set; } = string.Empty;

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
