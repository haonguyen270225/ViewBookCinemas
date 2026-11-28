namespace ViewBookCinemas.API.Models.DTOs
{
    public class MovieResponseDto
    {
        public int MovieId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DurationMinutes { get; set; }

        public DateOnly? ReleaseDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public string? AgeRating { get; set; }

        public string? Language { get; set; }

        public string? Director { get; set; }

        public string? PosterUrl { get; set; }

        public string? TrailerUrl { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public List<MovieGenreResponseDto> Genres { get; set; }
            = new List<MovieGenreResponseDto>();
    }

    public class MovieGenreResponseDto
    {
        public int GenreId { get; set; }

        public string GenreName { get; set; } = string.Empty;
    }
}