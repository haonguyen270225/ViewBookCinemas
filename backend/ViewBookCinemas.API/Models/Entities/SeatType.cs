
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("SeatTypes", Schema = "dbo")]
    public class SeatType
    {
        [Key]
        public int SeatTypeId { get; set; }

        [Required]
        [StringLength(50)]
        public string SeatTypeName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal AdditionalPrice { get; set; }

        [Required]
        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
