
namespace ViewBookCinemas.API.Models.DTOs.Payment
{
    public class PaymentStatisticsDto
    {
        public int TotalTransactions { get; set; }

        public int SuccessCount { get; set; }

        public int FailedCount { get; set; }

        public int PendingCount { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal SuccessAmount { get; set; }
    }
}
