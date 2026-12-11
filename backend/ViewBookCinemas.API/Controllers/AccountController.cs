using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Account;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/account")]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        private int? GetCurrentUserId()
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (int.TryParse(userId, out int id))
            {
                return id;
            }

            return null;
        }

        // GET: api/account/profile
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile(
            CancellationToken cancellationToken)
        {
            int? userId = GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Không xác định được tài khoản đăng nhập."
                });
            }

            var profile = await _accountService.GetProfileAsync(
                userId.Value,
                cancellationToken);

            if (profile == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy thông tin tài khoản."
                });
            }

            return Ok(profile);
        }

        // PUT: api/account/profile
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(
            [FromBody] UpdateAccountProfileRequestDto request,
            CancellationToken cancellationToken)
        {
            int? userId = GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Không xác định được tài khoản đăng nhập."
                });
            }

            try
            {
                var profile = await _accountService.UpdateProfileAsync(
                    userId.Value,
                    request,
                    cancellationToken);

                if (profile == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy thông tin tài khoản."
                    });
                }

                return Ok(profile);
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        // PUT: api/account/change-password
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangeAccountPasswordRequestDto request,
            CancellationToken cancellationToken)
        {
            int? userId = GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Không xác định được tài khoản đăng nhập."
                });
            }

            try
            {
                bool result = await _accountService.ChangePasswordAsync(
                    userId.Value,
                    request,
                    cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy tài khoản."
                    });
                }

                return Ok(new
                {
                    message = "Đổi mật khẩu thành công."
                });
            }
            catch (UnauthorizedAccessException exception)
            {
                return Unauthorized(new
                {
                    message = exception.Message
                });
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }
    }
}