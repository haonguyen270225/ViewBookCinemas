namespace ViewBookCinemas.API.Models.DTOs.MovieVersion
{
    public class MovieVersionResponseDto
    {
        public int MovieVersionId { get; set; }

        public int MovieId { get; set; }

        public string VersionName { get; set; } = string.Empty;

        public string AudioLanguage { get; set; } = string.Empty;

        public string? SubtitleLanguage { get; set; }

        public string VersionType { get; set; } = string.Empty;

        public bool Status { get; set; }
    }
}