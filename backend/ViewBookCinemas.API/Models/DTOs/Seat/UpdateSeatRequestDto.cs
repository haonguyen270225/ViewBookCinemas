
using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Seat
{
    public class UpdateSeatRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Loại ghế không hợp lệ.")]
        public int SeatTypeId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái ghế.")]
        [RegularExpression(
            "^(Active|Inactive)$",
            ErrorMessage = "Trạng thái ghế không hợp lệ."
        )]
        public string Status { get; set; } = "Active";
    }
}
