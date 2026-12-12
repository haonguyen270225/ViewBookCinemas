using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Booking
{
    public class BookingCreateRequestDto
    {
        [Range(1, int.MaxValue)]
        public int ShowtimeId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất một ghế.")]
        public List<int> SeatIds { get; set; } = new();

        public List<BookingItemRequestDto> Products { get; set; } = new();

        public List<BookingItemRequestDto> Combos { get; set; } = new();

        [StringLength(50)]
        public string? PromotionCode { get; set; }

        [Required]
        [RegularExpression("^(MoMo|Card)$",
            ErrorMessage = "Phương thức thanh toán không hợp lệ.")]
        public string PaymentMethod { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999999")]
        public decimal PaymentAmount { get; set; }
    }

    public class BookingItemRequestDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Range(1, 999)]
        public int Quantity { get; set; }
    }
}