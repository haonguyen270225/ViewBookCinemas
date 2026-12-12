
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.AdminAccount;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class AdminAccountService : IAdminAccountService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AdminAccountService(
            ApplicationDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<List<AdminAccountResponseDto>> GetAllAccountsAsync(
            string? keyword,
            string? status,
            int? roleId,
            CancellationToken cancellationToken)
        {
            var query = _context.Users
                .AsNoTracking()
                .Include(user => user.Role)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string search = keyword.Trim();

                query = query.Where(user =>
                    user.Username.Contains(search) ||
                    user.Email.Contains(search) ||
                    user.FullName.Contains(search) ||
                    (user.PhoneNumber != null &&
                     user.PhoneNumber.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                string normalizedStatus = NormalizeStatus(status);

                query = query.Where(user =>
                    user.Status == normalizedStatus);
            }

            if (roleId.HasValue)
            {
                query = query.Where(user =>
                    user.RoleId == roleId.Value);
            }

            var users = await query
                .OrderByDescending(user => user.CreatedAt)
                .ThenByDescending(user => user.UserId)
                .ToListAsync(cancellationToken);

            return users.Select(MapToResponse).ToList();
        }

        public async Task<AdminAccountResponseDto?> GetAccountByIdAsync(
            int userId,
            CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Include(item => item.Role)
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            return user == null ? null : MapToResponse(user);
        }

        public async Task<AdminAccountStatisticsDto> GetStatisticsAsync(
            CancellationToken cancellationToken)
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);

            var statistics = await _context.Users
                .AsNoTracking()
                .GroupBy(user => 1)
                .Select(group => new AdminAccountStatisticsDto
                {
                    Total = group.Count(),
                    Active = group.Count(user =>
                        user.Status == "Active"),
                    Inactive = group.Count(user =>
                        user.Status == "Inactive"),
                    NewToday = group.Count(user =>
                        user.CreatedAt >= today &&
                        user.CreatedAt < tomorrow)
                })
                .FirstOrDefaultAsync(cancellationToken)
                ?? new AdminAccountStatisticsDto();

            statistics.Roles = await GetRolesAsync(cancellationToken);

            return statistics;
        }

        public async Task<List<AdminAccountRoleDto>> GetRolesAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Roles
                .AsNoTracking()
                .OrderBy(role => role.RoleId)
                .Select(role => new AdminAccountRoleDto
                {
                    RoleId = role.RoleId,
                    RoleName = role.RoleName,
                    Description = role.Description,
                    Status = role.Status,
                    UserCount = role.Users.Count()
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<AdminAccountResponseDto?> UpdateAccountAsync(
            int userId,
            UpdateAdminAccountRequestDto request,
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

            string username = request.Username.Trim();
            string email = request.Email.Trim();

            bool usernameExists = await _context.Users.AnyAsync(
                item => item.UserId != userId &&
                        item.Username.ToLower() == username.ToLower(),
                cancellationToken);

            if (usernameExists)
            {
                throw new InvalidOperationException(
                    "Tên đăng nhập đã được sử dụng.");
            }

            bool emailExists = await _context.Users.AnyAsync(
                item => item.UserId != userId &&
                        item.Email.ToLower() == email.ToLower(),
                cancellationToken);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email đã được sử dụng.");
            }

            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                throw new ArgumentException(
                    "Họ và tên không được để trống.");
            }

            if (request.DateOfBirth.HasValue &&
                request.DateOfBirth.Value >
                DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException(
                    "Ngày sinh không được lớn hơn ngày hiện tại.");
            }

            if (!string.IsNullOrWhiteSpace(request.Gender) &&
                request.Gender != "Male" &&
                request.Gender != "Female" &&
                request.Gender != "Other")
            {
                throw new ArgumentException(
                    "Giới tính không hợp lệ.");
            }

            user.Username = username;
            user.Email = email;
            user.FullName = request.FullName.Trim();

            user.PhoneNumber =
                string.IsNullOrWhiteSpace(request.PhoneNumber)
                    ? null
                    : request.PhoneNumber.Trim();

            user.DateOfBirth = request.DateOfBirth;

            user.Gender =
                string.IsNullOrWhiteSpace(request.Gender)
                    ? null
                    : request.Gender.Trim();

            user.AvatarUrl =
                string.IsNullOrWhiteSpace(request.AvatarUrl)
                    ? null
                    : request.AvatarUrl.Trim();

            user.Address =
                string.IsNullOrWhiteSpace(request.Address)
                    ? null
                    : request.Address.Trim();

            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(user);
        }

        public async Task<AdminAccountResponseDto?> UpdateAccountRoleAsync(
            int userId,
            int roleId,
            int currentAdminId,
            CancellationToken cancellationToken)
        {
            if (userId == currentAdminId)
            {
                throw new InvalidOperationException(
                    "Bạn không thể tự thay đổi quyền của tài khoản đang đăng nhập.");
            }

            var user = await _context.Users
                .Include(item => item.Role)
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            if (user == null)
            {
                return null;
            }

            var newRole = await _context.Roles
                .FirstOrDefaultAsync(
                    role => role.RoleId == roleId,
                    cancellationToken);

            if (newRole == null)
            {
                throw new ArgumentException("Vai trò không tồn tại.");
            }

            if (!newRole.Status)
            {
                throw new InvalidOperationException(
                    "Không thể gán vai trò đã bị vô hiệu hóa.");
            }

            if (user.RoleId == newRole.RoleId)
            {
                return MapToResponse(user);
            }

            if (user.Status == "Active" &&
                user.Role.RoleName == "Admin" &&
                !string.Equals(
                    newRole.RoleName,
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                await EnsureAnotherActiveAdminExistsAsync(
                    cancellationToken);
            }

            user.RoleId = newRole.RoleId;
            user.Role = newRole;
            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(user);
        }

        public async Task<AdminAccountResponseDto?> UpdateAccountStatusAsync(
            int userId,
            string status,
            int currentAdminId,
            CancellationToken cancellationToken)
        {
            status = NormalizeStatus(status);

            if (status != "Active" && status != "Inactive")
            {
                throw new ArgumentException(
                    "Trạng thái chỉ được là Active hoặc Inactive.");
            }

            if (userId == currentAdminId && status == "Inactive")
            {
                throw new InvalidOperationException(
                    "Bạn không thể tự khóa tài khoản đang đăng nhập.");
            }

            var user = await _context.Users
                .Include(item => item.Role)
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            if (user == null)
            {
                return null;
            }

            if (user.Status == status)
            {
                return MapToResponse(user);
            }

            if (status == "Inactive" &&
                user.Status == "Active" &&
                user.Role.RoleName == "Admin")
            {
                await EnsureAnotherActiveAdminExistsAsync(
                    cancellationToken);
            }

            user.Status = status;
            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(user);
        }

        public async Task<ResetAdminAccountPasswordResponseDto?>
            ResetAccountPasswordAsync(
                int userId,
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

            if (user.Status != "Active")
            {
                throw new InvalidOperationException(
                    "Không thể đặt lại mật khẩu cho tài khoản đang bị khóa.");
            }

            string temporaryPassword = GenerateTemporaryPassword();

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                temporaryPassword);

            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);

            return new ResetAdminAccountPasswordResponseDto
            {
                Account = MapToResponse(user),
                TemporaryPassword = temporaryPassword
            };
        }

        private async Task EnsureAnotherActiveAdminExistsAsync(
            CancellationToken cancellationToken)
        {
            int activeAdminCount = await _context.Users
                .CountAsync(
                    user =>
                        user.Status == "Active" &&
                        user.Role.RoleName == "Admin" &&
                        user.Role.Status,
                    cancellationToken);

            if (activeAdminCount <= 1)
            {
                throw new InvalidOperationException(
                    "Không thể thực hiện thao tác vì hệ thống phải có ít nhất một Admin đang hoạt động.");
            }
        }

        private static string GenerateTemporaryPassword()
        {
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnopqrstuvwxyz";
            const string digits = "23456789";
            const string special = "!@#$";

            string all = upper + lower + digits + special;
            var password = new char[14];

            password[0] = upper[
                RandomNumberGenerator.GetInt32(upper.Length)];

            password[1] = lower[
                RandomNumberGenerator.GetInt32(lower.Length)];

            password[2] = digits[
                RandomNumberGenerator.GetInt32(digits.Length)];

            password[3] = special[
                RandomNumberGenerator.GetInt32(special.Length)];

            for (int i = 4; i < password.Length; i++)
            {
                password[i] = all[
                    RandomNumberGenerator.GetInt32(all.Length)];
            }

            for (int i = password.Length - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);

                (password[i], password[j]) =
                    (password[j], password[i]);
            }

            return new string(password);
        }

        private static string NormalizeStatus(string status)
        {
            return status.Trim().ToLowerInvariant() switch
            {
                "active" => "Active",
                "inactive" => "Inactive",
                _ => status.Trim()
            };
        }

        private static AdminAccountResponseDto MapToResponse(User user)
        {
            return new AdminAccountResponseDto
            {
                UserId = user.UserId,
                RoleId = user.RoleId,

                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,

                PhoneNumber = user.PhoneNumber,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                AvatarUrl = user.AvatarUrl,
                Address = user.Address,

                Status = user.Status,
                RoleName = user.Role.RoleName,
                RoleStatus = user.Role.Status,

                IsEmailVerified = user.IsEmailVerified,

                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }
}
