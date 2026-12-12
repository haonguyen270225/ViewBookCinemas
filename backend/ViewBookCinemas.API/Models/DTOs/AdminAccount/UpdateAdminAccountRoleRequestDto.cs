using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.AdminAccount
{
    public class UpdateAdminAccountRoleRequestDto
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "RoleId không hợp lệ.")]
        public int RoleId { get; set; }
    }
}