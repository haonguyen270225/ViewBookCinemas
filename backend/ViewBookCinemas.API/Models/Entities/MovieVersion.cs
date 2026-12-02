
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("MovieVersions", Schema = "dbo")]
    public class MovieVersion
    {
        [Key]
        public int MovieVersionId { get; set; }

        [Required]
        public int MovieId { get; set; }

        [Required]
        [StringLength(100)]
        public string VersionName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string AudioLanguage { get; set; } = string.Empty;

        [StringLength(50)]
        public string? SubtitleLanguage { get; set; }

        [Required]
        [StringLength(20)]
        public string VersionType { get; set; } = string.Empty;

        [Required]
        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
