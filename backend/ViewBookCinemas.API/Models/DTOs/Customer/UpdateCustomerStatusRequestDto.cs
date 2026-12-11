using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Customer
{
    public class UpdateCustomerStatusRequestDto
    {
        [Required]
        [RegularExpression("^(Active|Inactive)$",
            ErrorMessage = "Trạng thái chỉ được là Active hoặc Inactive.")]
        public string Status { get; set; } = "Active";
    }
}