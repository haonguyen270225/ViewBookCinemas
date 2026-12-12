namespace ViewBookCinemas.API.Models.DTOs.AdminAccount
{
    public class ResetAdminAccountPasswordResponseDto
    {
        public AdminAccountResponseDto Account { get; set; } = null!;

        public string TemporaryPassword { get; set; } = string.Empty;
    }
}
