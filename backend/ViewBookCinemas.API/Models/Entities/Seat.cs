
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("Seats", Schema = "dbo")]
    public class Seat
    {
        [Key]
        public int SeatId { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required]
        public int SeatTypeId { get; set; }

        [Required]
        [StringLength(5)]
        public string SeatRow { get; set; } = string.Empty;

        [Required]
        public int SeatNumber { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
