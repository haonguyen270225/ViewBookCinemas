using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Customer;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize(Roles = "Admin")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: api/customers
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers(
            [FromQuery] string? keyword,
            [FromQuery] string? status)
        {
            var customers = await _customerService.GetAllCustomersAsync(
                keyword,
                status
            );

            return Ok(customers);
        }

        // GET: api/customers/statistics
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var statistics =
                await _customerService.GetCustomerStatisticsAsync();

            return Ok(statistics);
        }

        // GET: api/customers/1
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetCustomerById(int userId)
        {
            var customer =
                await _customerService.GetCustomerByIdAsync(userId);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng."
                });
            }

            return Ok(customer);
        }

        // PUT: api/customers/1
        [HttpPut("{userId:int}")]
        public async Task<IActionResult> UpdateCustomer(
            int userId,
            [FromBody] UpdateCustomerRequestDto request)
        {
            if (request.DateOfBirth.HasValue &&
                request.DateOfBirth.Value >
                DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest(new
                {
                    message = "Ngày sinh không được lớn hơn ngày hiện tại."
                });
            }

            try
            {
                var customer =
                    await _customerService.UpdateCustomerAsync(
                        userId,
                        request
                    );

                if (customer == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy khách hàng."
                    });
                }

                return Ok(customer);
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

        // PATCH: api/customers/1/status
        [HttpPatch("{userId:int}/status")]
        public async Task<IActionResult> UpdateCustomerStatus(
            int userId,
            [FromBody] UpdateCustomerStatusRequestDto request)
        {
            var customer =
                await _customerService.UpdateCustomerStatusAsync(
                    userId,
                    request.Status
                );

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng."
                });
            }

            return Ok(customer);
        }

        // PATCH: api/customers/1/username
        [HttpPatch("{userId:int}/username")]
        public async Task<IActionResult> UpdateCustomerUsername(
            int userId,
            [FromBody] UpdateCustomerUsernameRequestDto request)
        {
            try
            {
                var customer =
                    await _customerService.UpdateCustomerUsernameAsync(
                        userId,
                        request.Username
                    );

                if (customer == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy khách hàng."
                    });
                }

                return Ok(customer);
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
        }

        // POST: api/customers/1/reset-password
        [HttpPost("{userId:int}/reset-password")]
        public async Task<IActionResult> ResetCustomerPassword(int userId)
        {
            try
            {
                var result =
                    await _customerService.ResetCustomerPasswordAsync(userId);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy khách hàng."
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