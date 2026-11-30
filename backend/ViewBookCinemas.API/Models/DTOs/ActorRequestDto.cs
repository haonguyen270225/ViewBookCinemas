
using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Actor
{
    public class ActorRequestDto
    {
        [Required(ErrorMessage = "Vui lòng nhập tên diễn viên.")]
        [StringLength(150, ErrorMessage = "Tên diễn viên không được vượt quá 150 ký tự.")]
        public string FullName { get; set; } = string.Empty;

        public string? Biography { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        [StringLength(10, ErrorMessage = "Giới tính không được vượt quá 10 ký tự.")]
        public string? Gender { get; set; }

        [StringLength(100, ErrorMessage = "Quốc tịch không được vượt quá 100 ký tự.")]
        public string? Nationality { get; set; }

        [StringLength(500, ErrorMessage = "Đường dẫn ảnh không được vượt quá 500 ký tự.")]
        public string? AvatarUrl { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái.")]
        [StringLength(20)]
        public string Status { get; set; } = "Active";
    }
}
