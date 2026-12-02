
namespace ViewBookCinemas.API.Models.DTOs.Room
{
    public class RoomResponseDto
    {
        public int RoomId { get; set; }

        public int CinemaId { get; set; }

        public string RoomName { get; set; } = string.Empty;

        public string? RoomType { get; set; }

        public int Capacity { get; set; }

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
