using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Combo
{
    public class UpdateComboStatusRequestDto
    {
        [Required(ErrorMessage = "Trạng thái không được để trống.")]
        [RegularExpression("^(Active|Inactive)$",
            ErrorMessage = "Trạng thái chỉ được là Active hoặc Inactive.")]
        public string Status { get; set; } = "Active";
    }
}