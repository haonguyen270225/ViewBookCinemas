
namespace ViewBookCinemas.API.Models.DTOs.Showtime
{
    public class ShowtimeResponseDto
    {
        public int ShowtimeId { get; set; }

        public int MovieVersionId { get; set; }

        public string MovieTitle { get; set; } = string.Empty;

        public string VersionName { get; set; } = string.Empty;

        public string AudioLanguage { get; set; } = string.Empty;

        public string? SubtitleLanguage { get; set; }

        public string VersionType { get; set; } = string.Empty;

        public int MovieId { get; set; }

        public int CinemaId { get; set; }

        public string CinemaName { get; set; } = string.Empty;

        public int RoomId { get; set; }

        public string RoomName { get; set; } = string.Empty;

        public string? RoomType { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public decimal BasePrice { get; set; }

        public string Status { get; set; } = "Scheduled";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
