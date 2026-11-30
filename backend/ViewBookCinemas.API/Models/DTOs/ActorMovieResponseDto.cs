
namespace ViewBookCinemas.API.Models.DTOs.Actor
{
    public class ActorMovieResponseDto
    {
        public int MovieId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? PosterUrl { get; set; }

        public string? CharacterName { get; set; }

        public string? RoleType { get; set; }

        public int DisplayOrder { get; set; }
    }
}
