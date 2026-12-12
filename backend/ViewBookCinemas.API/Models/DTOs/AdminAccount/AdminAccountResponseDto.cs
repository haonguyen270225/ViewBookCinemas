namespace ViewBookCinemas.API.Models.DTOs.AdminAccount
{
    public class AdminAccountResponseDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }

        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Address { get; set; }

        public string Status { get; set; } = "Active";
        public string RoleName { get; set; } = string.Empty;
        public bool RoleStatus { get; set; }

        public bool IsEmailVerified { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}