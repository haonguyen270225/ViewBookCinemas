
using ViewBookCinemas.API.Models.DTOs.AdminAccount;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IAdminAccountService
    {
        Task<List<AdminAccountResponseDto>> GetAllAccountsAsync(
            string? keyword,
            string? status,
            int? roleId,
            CancellationToken cancellationToken);

        Task<AdminAccountResponseDto?> GetAccountByIdAsync(
            int userId,
            CancellationToken cancellationToken);

        Task<AdminAccountStatisticsDto> GetStatisticsAsync(
            CancellationToken cancellationToken);

        Task<List<AdminAccountRoleDto>> GetRolesAsync(
            CancellationToken cancellationToken);

        Task<AdminAccountResponseDto?> UpdateAccountAsync(
            int userId,
            UpdateAdminAccountRequestDto request,
            CancellationToken cancellationToken);

        Task<AdminAccountResponseDto?> UpdateAccountRoleAsync(
            int userId,
            int roleId,
            int currentAdminId,
            CancellationToken cancellationToken);

        Task<AdminAccountResponseDto?> UpdateAccountStatusAsync(
            int userId,
            string status,
            int currentAdminId,
            CancellationToken cancellationToken);

        Task<ResetAdminAccountPasswordResponseDto?> ResetAccountPasswordAsync(
            int userId,
            CancellationToken cancellationToken);
    }
}
