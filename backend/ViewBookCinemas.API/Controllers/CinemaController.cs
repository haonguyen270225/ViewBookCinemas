
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Cinema;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/cinemas")]
    public class CinemaController : ControllerBase
    {
        private readonly ICinemaService _cinemaService;

        public CinemaController(ICinemaService cinemaService)
        {
            _cinemaService = cinemaService;
        }

        // GET: api/cinemas
        // GET: api/cinemas?keyword=Can Tho
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<CinemaResponseDto>>> GetAllCinemas(
            [FromQuery] string? keyword
        )
        {
            var cinemas = await _cinemaService.GetAllCinemasAsync(keyword);

            return Ok(cinemas);
        }

        // GET: api/cinemas/1
        [HttpGet("{cinemaId:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CinemaResponseDto>> GetCinemaById(
            int cinemaId
        )
        {
            var cinema = await _cinemaService.GetCinemaByIdAsync(cinemaId);

            if (cinema == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy rạp chiếu."
                });
            }

            return Ok(cinema);
        }

        // POST: api/cinemas
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CinemaResponseDto>> CreateCinema(
            [FromBody] CinemaRequestDto request
        )
        {
            var validationResult = ValidateCinemaRequest(request);

            if (validationResult != null)
            {
                return validationResult;
            }

            var isDuplicate =
                await _cinemaService.IsCinemaNameExistsAsync(
                    request.CinemaName
                );

            if (isDuplicate)
            {
                return Conflict(new
                {
                    message = "Tên rạp chiếu này đã tồn tại."
                });
            }

            var cinema = await _cinemaService.CreateCinemaAsync(request);

            return CreatedAtAction(
                nameof(GetCinemaById),
                new { cinemaId = cinema.CinemaId },
                cinema
            );
        }

        // PUT: api/cinemas/1
        [HttpPut("{cinemaId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CinemaResponseDto>> UpdateCinema(
            int cinemaId,
            [FromBody] CinemaRequestDto request
        )
        {
            var validationResult = ValidateCinemaRequest(request);

            if (validationResult != null)
            {
                return validationResult;
            }

            var existingCinema =
                await _cinemaService.GetCinemaByIdAsync(cinemaId);

            if (existingCinema == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy rạp chiếu."
                });
            }

            var isDuplicate =
                await _cinemaService.IsCinemaNameExistsAsync(
                    request.CinemaName,
                    cinemaId
                );

            if (isDuplicate)
            {
                return Conflict(new
                {
                    message = "Tên rạp chiếu này đã tồn tại."
                });
            }

            var cinema = await _cinemaService.UpdateCinemaAsync(
                cinemaId,
                request
            );

            return Ok(cinema);
        }

        // DELETE: api/cinemas/1
        [HttpDelete("{cinemaId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCinema(int cinemaId)
        {
            var cinema =
                await _cinemaService.GetCinemaByIdAsync(cinemaId);

            if (cinema == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy rạp chiếu."
                });
            }

            var isInUse =
                await _cinemaService.IsCinemaInUseAsync(cinemaId);

            if (isInUse)
            {
                return Conflict(new
                {
                    message = "Không thể xóa rạp chiếu vì rạp đang có phòng chiếu. Vui lòng xử lý các phòng chiếu liên quan trước."
                });
            }

            await _cinemaService.DeleteCinemaAsync(cinemaId);

            return Ok(new
            {
                message = "Xóa rạp chiếu thành công."
            });
        }

        // Validate request
        private ActionResult? ValidateCinemaRequest(
            CinemaRequestDto request
        )
        {
            if (string.IsNullOrWhiteSpace(request.CinemaName))
            {
                return BadRequest(new
                {
                    message = "Tên rạp không được để trống."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Address))
            {
                return BadRequest(new
                {
                    message = "Địa chỉ không được để trống."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Province))
            {
                return BadRequest(new
                {
                    message = "Tỉnh/thành phố không được để trống."
                });
            }

            if (request.Status != "Active" &&
                request.Status != "Inactive")
            {
                return BadRequest(new
                {
                    message = "Trạng thái chỉ được là Active hoặc Inactive."
                });
            }

            if (!IsValidTime(request.OpeningTime))
            {
                return BadRequest(new
                {
                    message = "Giờ mở cửa không hợp lệ. Định dạng yêu cầu HH:mm."
                });
            }

            if (!IsValidTime(request.ClosingTime))
            {
                return BadRequest(new
                {
                    message = "Giờ đóng cửa không hợp lệ. Định dạng yêu cầu HH:mm."
                });
            }

            return null;
        }

        private static bool IsValidTime(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            return TimeOnly.TryParse(
                value,
                CultureInfo.InvariantCulture,
                out _
            );
        }
    }
}
