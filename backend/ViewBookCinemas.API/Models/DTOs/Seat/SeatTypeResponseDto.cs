
namespace ViewBookCinemas.API.Models.DTOs.Seat
{
    public class SeatTypeResponseDto
    {
        public int SeatTypeId { get; set; }

        public string SeatTypeName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal AdditionalPrice { get; set; }

        public bool Status { get; set; }
    }
}
