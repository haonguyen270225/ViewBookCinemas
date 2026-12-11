using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Customer
{
    public class UpdateCustomerUsernameRequestDto
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
        [StringLength(30, MinimumLength = 4,
            ErrorMessage = "Tên đăng nhập phải có từ 4 đến 30 ký tự.")]
        [RegularExpression(@"^[a-zA-Z0-9_.]+$",
            ErrorMessage = "Tên đăng nhập chỉ được chứa chữ, số, dấu chấm và dấu gạch dưới.")]
        public string Username { get; set; } = string.Empty;
    }
}
