using ViewBookCinemas.API.Models.DTOs.Account;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IAccountService
    {
        Task<AccountProfileResponseDto?> GetProfileAsync(
            int userId,
            CancellationToken cancellationToken);

        Task<AccountProfileResponseDto?> UpdateProfileAsync(
            int userId,
            UpdateAccountProfileRequestDto request,
            CancellationToken cancellationToken);

        Task<bool> ChangePasswordAsync(
            int userId,
            ChangeAccountPasswordRequestDto request,
            CancellationToken cancellationToken);
    }
}