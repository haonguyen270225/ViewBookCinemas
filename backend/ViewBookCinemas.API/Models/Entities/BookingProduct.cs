using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("BookingProducts", Schema = "dbo")]
    public class BookingProduct
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookingProductId { get; set; }

        [Required]
        public int BookingId { get; set; }

        public int? ProductId { get; set; }

        public int? ComboId { get; set; }

        [Required]
        [StringLength(150)]
        public string ItemName { get; set; } = string.Empty;

        [Required]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }

        public Product? Product { get; set; }

        public Combo? Combo { get; set; }
    }
}