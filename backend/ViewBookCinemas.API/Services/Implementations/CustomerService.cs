using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Customer;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        private const string CustomerRole = "Customer";

        public CustomerService(
            ApplicationDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // Lấy danh sách khách hàng
        public async Task<List<CustomerResponseDto>> GetAllCustomersAsync(
            string? keyword = null,
            string? status = null)
        {
            var query = _context.Users
                .AsNoTracking()
                .Where(user => user.Role.RoleName == CustomerRole);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string search = keyword.Trim();

                query = query.Where(user =>
                    user.FullName.Contains(search) ||
                    user.Username.Contains(search) ||
                    user.Email.Contains(search) ||
                    (user.PhoneNumber != null &&
                     user.PhoneNumber.Contains(search))
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                string normalizedStatus = NormalizeStatus(status);

                query = query.Where(user =>
                    user.Status == normalizedStatus
                );
            }

            var customers = await query
                .OrderByDescending(user => user.CreatedAt)
                .ThenByDescending(user => user.UserId)
                .Select(user => new CustomerResponseDto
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
                    Status = user.Status,
                    RoleName = user.Role.RoleName,
                    IsEmailVerified = user.IsEmailVerified,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt
                })
                .ToListAsync();

            return customers;
        }

        // Lấy chi tiết khách hàng
        public async Task<CustomerResponseDto?> GetCustomerByIdAsync(
            int userId)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(user =>
                    user.UserId == userId &&
                    user.Role.RoleName == CustomerRole
                )
                .Select(user => new CustomerResponseDto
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
                    Status = user.Status,
                    RoleName = user.Role.RoleName,
                    IsEmailVerified = user.IsEmailVerified,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt
                })
                .FirstOrDefaultAsync();
        }

        // Thống kê khách hàng
        public async Task<CustomerStatisticsDto> GetCustomerStatisticsAsync()
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);

            return await _context.Users
                .AsNoTracking()
                .Where(user => user.Role.RoleName == CustomerRole)
                .GroupBy(user => 1)
                .Select(group => new CustomerStatisticsDto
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
                .FirstOrDefaultAsync()
                ?? new CustomerStatisticsDto();
        }

        // Cập nhật thông tin khách hàng
        public async Task<CustomerResponseDto?> UpdateCustomerAsync(
            int userId,
            UpdateCustomerRequestDto request)
        {
            var customer = await _context.Users
                .Include(user => user.Role)
                .FirstOrDefaultAsync(user =>
                    user.UserId == userId &&
                    user.Role.RoleName == CustomerRole
                );

            if (customer == null)
            {
                return null;
            }

            string username = request.Username.Trim();
            string email = request.Email.Trim().ToLowerInvariant();

            bool usernameExists = await _context.Users.AnyAsync(user =>
                user.UserId != userId &&
                user.Username == username);

            if (usernameExists)
            {
                throw new InvalidOperationException(
                    "Tên đăng nhập đã được sử dụng.");
            }

            bool emailExists = await _context.Users.AnyAsync(user =>
                user.UserId != userId &&
                user.Email == email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email đã được sử dụng.");
            }

            ValidateCustomerData(
                request.FullName,
                request.PhoneNumber,
                request.DateOfBirth,
                request.Gender,
                request.AvatarUrl
            );

            customer.Username = username;
            customer.Email = email;
            customer.FullName = request.FullName.Trim();

            customer.PhoneNumber =
                string.IsNullOrWhiteSpace(request.PhoneNumber)
                    ? null
                    : request.PhoneNumber.Trim();

            customer.DateOfBirth = request.DateOfBirth;

            customer.Gender =
                string.IsNullOrWhiteSpace(request.Gender)
                    ? null
                    : request.Gender.Trim();

            customer.AvatarUrl =
                string.IsNullOrWhiteSpace(request.AvatarUrl)
                    ? null
                    : request.AvatarUrl.Trim();

            customer.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(customer);
        }

        // Khóa / mở khóa khách hàng
        public async Task<CustomerResponseDto?> UpdateCustomerStatusAsync(
            int userId,
            string status)
        {
            var customer = await _context.Users
                .Include(user => user.Role)
                .FirstOrDefaultAsync(user =>
                    user.UserId == userId &&
                    user.Role.RoleName == CustomerRole
                );

            if (customer == null)
            {
                return null;
            }

            if (status != "Active" && status != "Inactive")
            {
                throw new ArgumentException(
                    "Trạng thái tài khoản không hợp lệ.");
            }

            customer.Status = status;
            customer.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(customer);
        }

        // Đặt lại username
        public async Task<CustomerResponseDto?> UpdateCustomerUsernameAsync(
            int userId,
            string username)
        {
            var customer = await _context.Users
                .Include(user => user.Role)
                .FirstOrDefaultAsync(user =>
                    user.UserId == userId &&
                    user.Role.RoleName == CustomerRole
                );

            if (customer == null)
            {
                return null;
            }

            username = username.Trim();

            bool usernameExists = await _context.Users.AnyAsync(user =>
                user.UserId != userId &&
                user.Username == username);

            if (usernameExists)
            {
                throw new InvalidOperationException(
                    "Tên đăng nhập đã được sử dụng.");
            }

            customer.Username = username;
            customer.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(customer);
        }

        // Tạo mật khẩu tạm thời mới
        public async Task<ResetCustomerPasswordResponseDto?>
            ResetCustomerPasswordAsync(int userId)
        {
            var customer = await _context.Users
                .Include(user => user.Role)
                .FirstOrDefaultAsync(user =>
                    user.UserId == userId &&
                    user.Role.RoleName == CustomerRole
                );

            if (customer == null)
            {
                return null;
            }

            if (customer.Status != "Active")
            {
                throw new InvalidOperationException(
                    "Không thể đặt lại mật khẩu cho tài khoản đang bị khóa.");
            }

            string temporaryPassword = GenerateTemporaryPassword();

            customer.PasswordHash = _passwordHasher.HashPassword(
                customer,
                temporaryPassword
            );

            customer.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return new ResetCustomerPasswordResponseDto
            {
                Customer = MapToResponse(customer),
                TemporaryPassword = temporaryPassword
            };
        }

        // Kiểm tra thông tin
        private static void ValidateCustomerData(
            string fullName,
            string? phoneNumber,
            DateOnly? dateOfBirth,
            string? gender,
            string? avatarUrl)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new ArgumentException(
                    "Họ và tên không được để trống.");
            }

            if (!string.IsNullOrWhiteSpace(phoneNumber) &&
                phoneNumber.Trim().Length > 15)
            {
                throw new ArgumentException(
                    "Số điện thoại không được vượt quá 15 ký tự.");
            }

            if (dateOfBirth.HasValue &&
                dateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException(
                    "Ngày sinh không được lớn hơn ngày hiện tại.");
            }

            if (!string.IsNullOrWhiteSpace(gender) &&
                gender != "Male" &&
                gender != "Female" &&
                gender != "Other")
            {
                throw new ArgumentException(
                    "Giới tính không hợp lệ.");
            }

            if (!string.IsNullOrWhiteSpace(avatarUrl) &&
                avatarUrl.Trim().Length > 500)
            {
                throw new ArgumentException(
                    "Đường dẫn ảnh không được vượt quá 500 ký tự.");
            }
        }

        // Tạo mật khẩu ngẫu nhiên
        private static string GenerateTemporaryPassword()
        {
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnopqrstuvwxyz";
            const string digits = "23456789";
            const string special = "!@#$";

            string all = upper + lower + digits + special;

            var password = new char[14];

            password[0] = upper[RandomNumberGenerator.GetInt32(upper.Length)];
            password[1] = lower[RandomNumberGenerator.GetInt32(lower.Length)];
            password[2] = digits[RandomNumberGenerator.GetInt32(digits.Length)];
            password[3] = special[RandomNumberGenerator.GetInt32(special.Length)];

            for (int i = 4; i < password.Length; i++)
            {
                password[i] = all[
                    RandomNumberGenerator.GetInt32(all.Length)];
            }

            // Trộn ngẫu nhiên thứ tự ký tự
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

        private static CustomerResponseDto MapToResponse(User customer)
        {
            return new CustomerResponseDto
            {
                UserId = customer.UserId,
                Username = customer.Username,
                Email = customer.Email,
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber,
                DateOfBirth = customer.DateOfBirth,
                Gender = customer.Gender,
                AvatarUrl = customer.AvatarUrl,
                Address = customer.Address,
                Status = customer.Status,
                RoleName = customer.Role.RoleName,
                IsEmailVerified = customer.IsEmailVerified,
                CreatedAt = customer.CreatedAt,
                UpdatedAt = customer.UpdatedAt
            };
        }
    }
}