
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Booking;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    [Authorize(Roles = "Admin,Manager")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        // GET: api/bookings
        // GET: api/bookings?userId=1
        // GET: api/bookings?bookingCode=VBC
        // GET: api/bookings?bookingStatus=Pending
        // GET: api/bookings?paymentStatus=Paid
        // GET: api/bookings?fromDate=2026-11-01&toDate=2026-11-30
        [HttpGet]

        public async Task<ActionResult<List<BookingResponseDto>>> GetAllBookings(
            [FromQuery] int? userId,
            [FromQuery] string? bookingCode,
            [FromQuery] string? bookingStatus,
            [FromQuery] string? paymentStatus,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate
        )
        {
            if (userId.HasValue && userId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "UserId không hợp lệ."
                });
            }

            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                return BadRequest(new
                {
                    message = "Ngày bắt đầu không được sau ngày kết thúc."
                });
            }

            var bookings = await _bookingService.GetAllBookingsAsync(
                userId,
                bookingCode,
                bookingStatus,
                paymentStatus,
                fromDate,
                toDate
            );

            return Ok(bookings);
        }

        // GET: api/bookings/statistics
        // GET: api/bookings/statistics?fromDate=2026-11-01&toDate=2026-11-30
        [HttpGet("statistics")]
        public async Task<ActionResult<BookingStatisticsDto>> GetBookingStatistics(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate
        )
        {
            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                return BadRequest(new
                {
                    message = "Ngày bắt đầu không được sau ngày kết thúc."
                });
            }

            var statistics =
                await _bookingService.GetBookingStatisticsAsync(
                    fromDate,
                    toDate
                );

            return Ok(statistics);
        }

        // GET: api/bookings/1
        [HttpGet("{bookingId:int}")]
        public async Task<ActionResult<BookingDetailDto>> GetBookingById(
            int bookingId
        )
        {
            if (bookingId <= 0)
            {
                return BadRequest(new
                {
                    message = "BookingId không hợp lệ."
                });
            }

            var booking = await _bookingService.GetBookingByIdAsync(
                bookingId
            );

            if (booking == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy đơn đặt vé."
                });
            }

            return Ok(booking);
        }
    }
}
