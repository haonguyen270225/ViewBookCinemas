
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.AdminAccount;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/admin/accounts")]
    [Authorize(Roles = "Admin")]
    public class AdminAccountController : ControllerBase
    {
        private readonly IAdminAccountService _adminAccountService;

        public AdminAccountController(
            IAdminAccountService adminAccountService)
        {
            _adminAccountService = adminAccountService;
        }

        private int? GetCurrentAdminId()
        {
            string? value = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(value, out int id)
                ? id
                : null;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAccounts(
            [FromQuery] string? keyword,
            [FromQuery] string? status,
            [FromQuery] int? roleId,
            CancellationToken cancellationToken)
        {
            var accounts =
                await _adminAccountService.GetAllAccountsAsync(
                    keyword,
                    status,
                    roleId,
                    cancellationToken);

            return Ok(accounts);
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics(
            CancellationToken cancellationToken)
        {
            var statistics =
                await _adminAccountService.GetStatisticsAsync(
                    cancellationToken);

            return Ok(statistics);
        }

        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles(
            CancellationToken cancellationToken)
        {
            var roles = await _adminAccountService.GetRolesAsync(
                cancellationToken);

            return Ok(roles);
        }

        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetAccountById(
            int userId,
            CancellationToken cancellationToken)
        {
            var account =
                await _adminAccountService.GetAccountByIdAsync(
                    userId,
                    cancellationToken);

            if (account == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy tài khoản."
                });
            }

            return Ok(account);
        }

        [HttpPut("{userId:int}")]
        public async Task<IActionResult> UpdateAccount(
            int userId,
            [FromBody] UpdateAdminAccountRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var account =
                    await _adminAccountService.UpdateAccountAsync(
                        userId,
                        request,
                        cancellationToken);

                if (account == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy tài khoản."
                    });
                }

                return Ok(account);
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

        [HttpPatch("{userId:int}/role")]
        public async Task<IActionResult> UpdateAccountRole(
            int userId,
            [FromBody] UpdateAdminAccountRoleRequestDto request,
            CancellationToken cancellationToken)
        {
            int? currentAdminId = GetCurrentAdminId();

            if (!currentAdminId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Không xác định được tài khoản Admin."
                });
            }

            try
            {
                var account =
                    await _adminAccountService.UpdateAccountRoleAsync(
                        userId,
                        request.RoleId,
                        currentAdminId.Value,
                        cancellationToken);

                if (account == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy tài khoản."
                    });
                }

                return Ok(account);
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

        [HttpPatch("{userId:int}/status")]
        public async Task<IActionResult> UpdateAccountStatus(
            int userId,
            [FromBody] UpdateAdminAccountStatusRequestDto request,
            CancellationToken cancellationToken)
        {
            int? currentAdminId = GetCurrentAdminId();

            if (!currentAdminId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Không xác định được tài khoản Admin."
                });
            }

            try
            {
                var account =
                    await _adminAccountService.UpdateAccountStatusAsync(
                        userId,
                        request.Status,
                        currentAdminId.Value,
                        cancellationToken);

                if (account == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy tài khoản."
                    });
                }

                return Ok(account);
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

        // POST: api/admin/accounts/1/reset-password
        [HttpPost("{userId:int}/reset-password")]
        public async Task<IActionResult> ResetAccountPassword(
            int userId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result =
                    await _adminAccountService.ResetAccountPasswordAsync(
                        userId,
                        cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy tài khoản."
                    });
                }

                return Ok(result);
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
        }
    }
}
