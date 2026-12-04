
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("Payments", Schema = "dbo")]
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string PaymentCode { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [Column(TypeName = "varchar(30)")]
        public string PaymentMethod { get; set; } = string.Empty;

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? PaymentProvider { get; set; }

        [StringLength(100)]
        [Column(TypeName = "varchar(100)")]
        public string? TransactionCode { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string PaymentStatus { get; set; } = "Pending";

        public DateTime? PaidAt { get; set; }

        [StringLength(500)]
        public string? FailureReason { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
