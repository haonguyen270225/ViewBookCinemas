using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Promotion;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/promotions")]
    public class PromotionController : ControllerBase
    {
        private readonly IPromotionService _service;

        public PromotionController(IPromotionService service)
        {
            _service = service;
        }

        // GET: api/promotions
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? keyword,
            [FromQuery] string? status,
            [FromQuery] string? discountType)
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
                    StringComparison.OrdinalIgnoreCase)
                    ? "Active"
                    : "Inactive";
            }

            if (!string.IsNullOrWhiteSpace(discountType))
            {
                if (!discountType.Equals("Percentage", StringComparison.OrdinalIgnoreCase) &&
                    !discountType.Equals("FixedAmount", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new
                    {
                        message = "Loại giảm giá chỉ được là Percentage hoặc FixedAmount."
                    });
                }

                discountType = discountType.Equals(
                    "Percentage",
                    StringComparison.OrdinalIgnoreCase)
                    ? "Percentage"
                    : "FixedAmount";
            }

            var result = await _service.GetAllAsync(
                keyword,
                status,
                discountType
            );

            return Ok(result);
        }

        // GET: api/promotions/statistics
        [HttpGet("statistics")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStatistics()
        {
            var result = await _service.GetStatisticsAsync();

            return Ok(result);
        }

        // GET: api/promotions/1
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Promotion ID không hợp lệ."
                });
            }

            var result = await _service.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khuyến mãi."
                });
            }

            return Ok(result);
        }

        // POST: api/promotions
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] PromotionRequestDto request)
        {
            try
            {
                var result = await _service.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.PromotionId },
                    result
                );
            }
            catch (ArgumentException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        // PUT: api/promotions/1
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] PromotionRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Promotion ID không hợp lệ."
                });
            }

            try
            {
                var result = await _service.UpdateAsync(id, request);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy khuyến mãi cần cập nhật."
                    });
                }

                return Ok(result);
            }
            catch (ArgumentException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        // PATCH: api/promotions/1/status
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdatePromotionStatusRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Promotion ID không hợp lệ."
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
                    message = "Không tìm thấy khuyến mãi."
                });
            }

            return Ok(result);
        }

        // DELETE: api/promotions/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Promotion ID không hợp lệ."
                });
            }

            try
            {
                var isDeleted = await _service.DeleteAsync(id);

                if (!isDeleted)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy khuyến mãi cần xóa."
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