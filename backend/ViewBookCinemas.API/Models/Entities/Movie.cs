
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("Movies", Schema = "dbo")]
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DurationMinutes { get; set; }

        [Column(TypeName = "date")]
        public DateOnly? ReleaseDate { get; set; }

        [Column(TypeName = "date")]
        public DateOnly? EndDate { get; set; }

        [StringLength(10)]
        public string? AgeRating { get; set; }

        [StringLength(50)]
        public string? Language { get; set; }

        [StringLength(150)]
        public string? Director { get; set; }

        [StringLength(500)]
        public string? PosterUrl { get; set; }

        [StringLength(500)]
        public string? TrailerUrl { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "ComingSoon";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Movie - Genre
        public ICollection<MovieGenre> MovieGenres { get; set; }
            = new List<MovieGenre>();

        // Movie - Actor
        public ICollection<MovieActor> MovieActors { get; set; }
            = new List<MovieActor>();
    }
}
