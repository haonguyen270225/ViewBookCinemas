
using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Room
{
    public class RoomRequestDto
    {
        [Required(ErrorMessage = "Vui lòng chọn rạp chiếu.")]
        [Range(1, int.MaxValue, ErrorMessage = "Rạp chiếu không hợp lệ.")]
        public int CinemaId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên phòng.")]
        [StringLength(100, ErrorMessage = "Tên phòng không được vượt quá 100 ký tự.")]
        public string RoomName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại phòng.")]
        [StringLength(30)]
        public string RoomType { get; set; } = "Standard";

        [Range(1, int.MaxValue, ErrorMessage = "Sức chứa phải lớn hơn 0.")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái.")]
        [StringLength(20)]
        public string Status { get; set; } = "Active";
    }
}
