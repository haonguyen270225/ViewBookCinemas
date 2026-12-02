
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Showtime;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/showtimes")]
    public class ShowtimeController : ControllerBase
    {
        private readonly IShowtimeService _showtimeService;

        public ShowtimeController(IShowtimeService showtimeService)
        {
            _showtimeService = showtimeService;
        }

        // GET: api/showtimes
        // GET: api/showtimes?movieId=1
        // GET: api/showtimes?cinemaId=1
        // GET: api/showtimes?roomId=1
        // GET: api/showtimes?date=2026-12-02
        // GET: api/showtimes?status=Scheduled
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<ShowtimeResponseDto>>> GetAllShowtimes(
            [FromQuery] int? movieId,
            [FromQuery] int? cinemaId,
            [FromQuery] int? roomId,
            [FromQuery] DateTime? date,
            [FromQuery] string? status
        )
        {
            var showtimes = await _showtimeService.GetAllShowtimesAsync(
                movieId,
                cinemaId,
                roomId,
                date,
                status
            );

            return Ok(showtimes);
        }

        // GET: api/showtimes/1
        [HttpGet("{showtimeId:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ShowtimeResponseDto>> GetShowtimeById(
            int showtimeId
        )
        {
            var showtime = await _showtimeService.GetShowtimeByIdAsync(
                showtimeId
            );

            if (showtime == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy lịch chiếu."
                });
            }

            return Ok(showtime);
        }

        // POST: api/showtimes
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ShowtimeResponseDto>> CreateShowtime(
            [FromBody] ShowtimeRequestDto request
        )
        {
            try
            {
                var showtime = await _showtimeService.CreateShowtimeAsync(
                    request
                );

                return CreatedAtAction(
                    nameof(GetShowtimeById),
                    new { showtimeId = showtime.ShowtimeId },
                    showtime
                );
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/showtimes/1
        [HttpPut("{showtimeId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ShowtimeResponseDto>> UpdateShowtime(
            int showtimeId,
            [FromBody] ShowtimeRequestDto request
        )
        {
            try
            {
                var showtime = await _showtimeService.UpdateShowtimeAsync(
                    showtimeId,
                    request
                );

                if (showtime == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy lịch chiếu."
                    });
                }

                return Ok(showtime);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/showtimes/1
        [HttpDelete("{showtimeId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteShowtime(int showtimeId)
        {
            try
            {
                var isDeleted = await _showtimeService.DeleteShowtimeAsync(
                    showtimeId
                );

                if (!isDeleted)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy lịch chiếu."
                    });
                }

                return Ok(new
                {
                    message = "Xóa lịch chiếu thành công."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
