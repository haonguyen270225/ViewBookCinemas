namespace ViewBookCinemas.API.Models.DTOs.AdminAccount
{
    public class AdminAccountStatisticsDto
    {
        public int Total { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
        public int NewToday { get; set; }

        public List<AdminAccountRoleDto> Roles { get; set; } = new();
    }
}