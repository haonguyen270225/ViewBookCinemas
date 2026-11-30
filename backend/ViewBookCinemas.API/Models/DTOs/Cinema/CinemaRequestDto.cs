
using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Cinema
{
    public class CinemaRequestDto
    {
        [Required(ErrorMessage = "Vui lòng nhập tên rạp.")]
        [StringLength(150)]
        public string CinemaName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành phố.")]
        [StringLength(100)]
        public string Province { get; set; } = string.Empty;

        [StringLength(100)]
        public string? District { get; set; }

        [StringLength(100)]
        public string? Ward { get; set; }

        [StringLength(15)]
        public string? PhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public string? OpeningTime { get; set; }

        public string? ClosingTime { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";
    }
}
