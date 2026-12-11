using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Combo;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/combos")]
    public class ComboController : ControllerBase
    {
        private readonly IComboService _service;

        public ComboController(IComboService service)
        {
            _service = service;
        }

        // GET: api/combos
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? keyword,
            [FromQuery] string? status)
        {
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase) &&
                    !status.Equals("Inactive", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new
                    {
                        message = "Trạng thái chỉ được là Active hoặc Inactive."
                    });
                }

                status = status.Equals(
                    "Active",
                    StringComparison.OrdinalIgnoreCase
                ) ? "Active" : "Inactive";
            }

            var result = await _service.GetAllAsync(keyword, status);

            return Ok(result);
        }

        // GET: api/combos/statistics
        [HttpGet("statistics")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStatistics()
        {
            var result = await _service.GetStatisticsAsync();

            return Ok(result);
        }

        // GET: api/combos/1
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Combo ID không hợp lệ."
                });
            }

            var result = await _service.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy combo."
                });
            }

            return Ok(result);
        }

        // POST: api/combos
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] ComboRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.ComboName))
            {
                return BadRequest(new
                {
                    message = "Tên combo không được để trống."
                });
            }

            try
            {
                var result = await _service.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.ComboId },
                    result
                );
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        // PUT: api/combos/1
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ComboRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Combo ID không hợp lệ."
                });
            }

            if (string.IsNullOrWhiteSpace(request.ComboName))
            {
                return BadRequest(new
                {
                    message = "Tên combo không được để trống."
                });
            }

            try
            {
                var result = await _service.UpdateAsync(id, request);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy combo cần cập nhật."
                    });
                }

                return Ok(result);
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        // PATCH: api/combos/1/status
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdateComboStatusRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Combo ID không hợp lệ."
                });
            }

            var result = await _service.UpdateStatusAsync(
                id,
                request.Status
            );

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy combo."
                });
            }

            return Ok(result);
        }

        // DELETE: api/combos/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Combo ID không hợp lệ."
                });
            }

            try
            {
                var isDeleted = await _service.DeleteAsync(id);

                if (!isDeleted)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy combo cần xóa."
                    });
                }

                return NoContent();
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