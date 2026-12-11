
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Product;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        // GET: api/products
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? keyword,
            [FromQuery] int? categoryId,
            [FromQuery] string? status)
        {
            if (categoryId.HasValue && categoryId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "CategoryId không hợp lệ."
                });
            }

            if (!string.IsNullOrWhiteSpace(status) &&
                !status.Equals("Active", StringComparison.OrdinalIgnoreCase) &&
                !status.Equals("Inactive", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message = "Trạng thái chỉ được là Active hoặc Inactive."
                });
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                status = status.Equals(
                    "Active",
                    StringComparison.OrdinalIgnoreCase)
                    ? "Active"
                    : "Inactive";
            }

            var products = await _service.GetAllAsync(
                keyword,
                categoryId,
                status
            );

            return Ok(products);
        }

        // GET: api/products/statistics
        [HttpGet("statistics")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStatistics()
        {
            var result = await _service.GetStatisticsAsync();

            return Ok(result);
        }

        // GET: api/products/1
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Product ID không hợp lệ."
                });
            }

            var product = await _service.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy sản phẩm."
                });
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] ProductRequestDto request)
        {
            try
            {
                var result = await _service.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.ProductId },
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

        // PUT: api/products/1
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ProductRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Product ID không hợp lệ."
                });
            }

            try
            {
                var result = await _service.UpdateAsync(id, request);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy sản phẩm cần cập nhật."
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

        // PATCH: api/products/1/status
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdateProductStatusRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Product ID không hợp lệ."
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
                    message = "Không tìm thấy sản phẩm."
                });
            }

            return Ok(result);
        }

        // DELETE: api/products/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Product ID không hợp lệ."
                });
            }

            try
            {
                var isDeleted = await _service.DeleteAsync(id);

                if (!isDeleted)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy sản phẩm cần xóa."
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
