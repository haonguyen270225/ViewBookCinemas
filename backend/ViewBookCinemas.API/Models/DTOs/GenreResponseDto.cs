
namespace ViewBookCinemas.API.Models.DTOs
{
    public class GenreResponseDto
    {
        public int GenreId { get; set; }

        public string GenreName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
