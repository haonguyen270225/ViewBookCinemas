using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("Tickets", Schema = "dbo")]
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketId { get; set; }

        [Required]
        public int BookingSeatId { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string TicketCode { get; set; } = string.Empty;

        [StringLength(500)]
        public string? QRCode { get; set; }

        public DateTime IssuedAt { get; set; }

        [Required]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string TicketStatus { get; set; } = "Valid";

        public DateTime? CheckedInAt { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}