
using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Showtime
{
    public class ShowtimeRequestDto
    {
        [Required(ErrorMessage = "Vui lòng chọn phiên bản phim.")]
        [Range(1, int.MaxValue, ErrorMessage = "Phiên bản phim không hợp lệ.")]
        public int MovieVersionId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phòng chiếu.")]
        [Range(1, int.MaxValue, ErrorMessage = "Phòng chiếu không hợp lệ.")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thời gian bắt đầu.")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thời gian kết thúc.")]
        public DateTime EndTime { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá vé.")]
        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Giá vé phải lớn hơn 0 và không vượt quá giới hạn cho phép.")]
        public decimal BasePrice { get; set; }

        [StringLength(20, ErrorMessage = "Trạng thái không được vượt quá 20 ký tự.")]
        public string Status { get; set; } = "Scheduled";
    }
}
