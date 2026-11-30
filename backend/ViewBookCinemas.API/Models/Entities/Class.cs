
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("Actors", Schema = "dbo")]
    public class Actor
    {
        [Key]
        public int ActorId { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        public string? Biography { get; set; }

        [Column(TypeName = "date")]
        public DateOnly? DateOfBirth { get; set; }

        [StringLength(10)]
        public string? Gender { get; set; }

        [StringLength(100)]
        public string? Nationality { get; set; }

        [StringLength(500)]
        public string? AvatarUrl { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<MovieActor> MovieActors { get; set; }
            = new List<MovieActor>();
    }
}
