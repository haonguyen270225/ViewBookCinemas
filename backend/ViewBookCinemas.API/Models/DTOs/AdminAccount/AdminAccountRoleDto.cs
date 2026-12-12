namespace ViewBookCinemas.API.Models.DTOs.AdminAccount
{
    public class AdminAccountRoleDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool Status { get; set; }
        public int UserCount { get; set; }
    }
}