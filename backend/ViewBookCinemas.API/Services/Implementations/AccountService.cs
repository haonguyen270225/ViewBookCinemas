using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Account;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AccountService(
            ApplicationDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<AccountProfileResponseDto?> GetProfileAsync(
            int userId,
            CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Include(item => item.Role)
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            if (user == null)
            {
                return null;
            }

            return MapToResponse(user);
        }

        public async Task<AccountProfileResponseDto?> UpdateProfileAsync(
            int userId,
            UpdateAccountProfileRequestDto request,
            CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .Include(item => item.Role)
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            if (user == null)
            {
                return null;
            }

            string email = request.Email.Trim();

            bool emailExists = await _context.Users
                .AnyAsync(
                    item => item.UserId != userId &&
                            item.Email.ToLower() == email.ToLower(),
                    cancellationToken);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email này đã được sử dụng bởi tài khoản khác.");
            }

            if (request.DateOfBirth.HasValue &&
                request.DateOfBirth.Value >
                DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException(
                    "Ngày sinh không được lớn hơn ngày hiện tại.");
            }

            if (!string.IsNullOrWhiteSpace(request.Gender))
            {
                string gender = request.Gender.Trim();

                if (gender != "Male" &&
                    gender != "Female" &&
                    gender != "Other")
                {
                    throw new ArgumentException(
                        "Giới tính chỉ được là Male, Female hoặc Other.");
                }

                user.Gender = gender;
            }
            else
            {
                user.Gender = null;
            }

            user.FullName = request.FullName.Trim();
            user.Email = email;

            user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim();

            user.DateOfBirth = request.DateOfBirth;

            user.AvatarUrl = string.IsNullOrWhiteSpace(request.AvatarUrl)
                ? null
                : request.AvatarUrl.Trim();

            user.Address = string.IsNullOrWhiteSpace(request.Address)
                ? null
                : request.Address.Trim();

            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(user);
        }

        public async Task<bool> ChangePasswordAsync(
            int userId,
            ChangeAccountPasswordRequestDto request,
            CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            if (user == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.PasswordHash) ||
                user.PasswordHash == "REPLACE_WITH_REAL_PASSWORD_HASH")
            {
                throw new InvalidOperationException(
                    "Tài khoản chưa có mật khẩu hợp lệ.");
            }

            var verificationResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    request.CurrentPassword);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException(
                    "Mật khẩu hiện tại không chính xác.");
            }

            if (request.CurrentPassword == request.NewPassword)
            {
                throw new ArgumentException(
                    "Mật khẩu mới phải khác mật khẩu hiện tại.");
            }

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.NewPassword);

            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        private static AccountProfileResponseDto MapToResponse(User user)
        {
            return new AccountProfileResponseDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                AvatarUrl = user.AvatarUrl,
                Address = user.Address,
                RoleName = user.Role.RoleName,
                IsEmailVerified = user.IsEmailVerified,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }
}