
using System;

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

        // Ngày dùng để thống kê và lọc báo cáo.
        public DateTime PaymentDate { get; set; }

        public string? FailureReason { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Thông tin đơn đặt vé.
        public string BookingCode { get; set; } = string.Empty;

        public string BookingStatus { get; set; } = string.Empty;

        // Thông tin phim và rạp.
        public string MovieTitle { get; set; } = "Chưa xác định";

        public string CinemaName { get; set; } = "Chưa xác định";

        // Đếm từ BookingSeats, không phụ thuộc Tickets.
        public int TotalSeats { get; set; }
    }
}
