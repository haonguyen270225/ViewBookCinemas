
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("CinemaRooms", Schema = "dbo")]
    public class CinemaRoom
    {
        [Key]
        public int RoomId { get; set; }

        [Required]
        public int CinemaId { get; set; }

        [Required]
        [StringLength(100)]
        public string RoomName { get; set; } = string.Empty;

        [StringLength(30)]
        public string? RoomType { get; set; }

        [Required]
        public int Capacity { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
