using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("ShowtimeSeat", Schema = "dbo")]
    public class ShowtimeSeat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ShowtimeSeatId { get; set; }

        [Required]
        public int ShowtimeId { get; set; }

        [Required]
        public int SeatId { get; set; }

        [Required]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string SeatStatus { get; set; } = "Available";

        public DateTime? HoldExpiredAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}