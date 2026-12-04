using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("BookingSeats", Schema = "dbo")]
    public class BookingSeat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookingSeatId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        public int ShowtimeSeatId { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TicketPrice { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}