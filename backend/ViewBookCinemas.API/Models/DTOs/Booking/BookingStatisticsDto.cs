
namespace ViewBookCinemas.API.Models.DTOs.Booking
{
    public class BookingStatisticsDto
    {
        public int TotalBookings { get; set; }

        public int PendingCount { get; set; }

        public int ConfirmedCount { get; set; }

        public int CancelledCount { get; set; }

        public int ExpiredCount { get; set; }

        public decimal TotalRevenue { get; set; }

        public decimal TicketRevenue { get; set; }

        public decimal ProductRevenue { get; set; }

        public decimal TotalDiscount { get; set; }
    }
}
