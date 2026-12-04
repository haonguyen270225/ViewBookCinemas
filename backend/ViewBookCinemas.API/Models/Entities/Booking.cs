using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("Bookings", Schema = "dbo")]
    public class Booking
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookingId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string BookingCode { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal TicketAmount { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal ProductAmount { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string BookingStatus { get; set; } = "Pending";

        [Required]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string PaymentStatus { get; set; } = "Unpaid";

        public DateTime? ExpiredAt { get; set; }

        public DateTime? ConfirmedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}