using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Booking;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    [Authorize]
    public class CustomerBookingController : ControllerBase
    {
        private readonly IBookingCreationService _bookingCreationService;

        public CustomerBookingController(
            IBookingCreationService bookingCreationService
        )
        {
            _bookingCreationService = bookingCreationService;
        }

        // POST: api/bookings
        [HttpPost]
        public async Task<ActionResult<BookingCreateResponseDto>> CreateBooking(
            [FromBody] BookingCreateRequestDto request,
            CancellationToken cancellationToken
        )
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out var userId) ||
                userId <= 0)
            {
                return Unauthorized(new
                {
                    message = "Không xác định được tài khoản đăng nhập."
                });
            }

            try
            {
                var result = await _bookingCreationService.CreateAsync(
                    userId,
                    request,
                    cancellationToken
                );

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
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
        }
    }
}