using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("BookingPromotions", Schema = "dbo")]
    public class BookingPromotion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookingPromotionId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        public int PromotionId { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal DiscountAmount { get; set; }

        public DateTime AppliedAt { get; set; }
    }
}