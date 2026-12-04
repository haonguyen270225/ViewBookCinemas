
namespace ViewBookCinemas.API.Models.DTOs.Payment
{
    public class PaymentResponseDto
    {
        public int PaymentId { get; set; }

        public int BookingId { get; set; }

        public string PaymentCode { get; set; } = string.Empty;

        public string PaymentMethod { get; set; } = string.Empty;

        public string? PaymentProvider { get; set; }

        public string? TransactionCode { get; set; }

        public decimal Amount { get; set; }

        public string PaymentStatus { get; set; } = string.Empty;

        public DateTime? PaidAt { get; set; }

        public string? FailureReason { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
