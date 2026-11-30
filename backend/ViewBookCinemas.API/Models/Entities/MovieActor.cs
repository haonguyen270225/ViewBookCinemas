
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("MovieActors", Schema = "dbo")]
    public class MovieActor
    {
        public int MovieId { get; set; }

        public int ActorId { get; set; }

        public string? CharacterName { get; set; }

        public string? RoleType { get; set; }

        public int DisplayOrder { get; set; } = 0;

        // Navigation properties
        public Movie Movie { get; set; } = null!;

        public Actor Actor { get; set; } = null!;
    }
}
