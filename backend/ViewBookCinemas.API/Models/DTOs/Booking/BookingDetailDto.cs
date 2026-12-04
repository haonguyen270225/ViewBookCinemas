
using ViewBookCinemas.API.Models.DTOs.Payment;

namespace ViewBookCinemas.API.Models.DTOs.Booking
{
    public class BookingDetailDto : BookingResponseDto
    {
        public List<BookingSeatDto> Seats { get; set; } = new();

        public List<BookingProductDto> Products { get; set; } = new();

        public List<BookingPromotionDto> Promotions { get; set; } = new();

        public List<PaymentResponseDto> Payments { get; set; } = new();
    }
}
