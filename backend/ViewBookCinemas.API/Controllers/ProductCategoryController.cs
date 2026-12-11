
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.ProductCategory;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/product-categories")]
    public class ProductCategoryController : ControllerBase
    {
        private readonly IProductCategoryService _service;

        public ProductCategoryController(IProductCategoryService service)
        {
            _service = service;
        }

        // GET: api/product-categories
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? keyword,
            [FromQuery] string? status)
        {
            bool? statusValue = null;

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status.Equals("Active", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("true", StringComparison.OrdinalIgnoreCase))
                {
                    statusValue = true;
                }
                else if (status.Equals("Inactive", StringComparison.OrdinalIgnoreCase) ||
                         status.Equals("false", StringComparison.OrdinalIgnoreCase))
                {
                    statusValue = false;
                }
                else
                {
                    return BadRequest(new
                    {
                        message = "Trạng thái chỉ được là Active hoặc Inactive."
                    });
                }
            }

            var categories = await _service.GetAllAsync(keyword, statusValue);

            return Ok(categories);
        }

        // GET: api/product-categories/statistics
        [HttpGet("statistics")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStatistics()
        {
            var result = await _service.GetStatisticsAsync();

            return Ok(result);
        }

        // GET: api/product-categories/1
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Category ID không hợp lệ."
                });
            }

            var category = await _service.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy danh mục."
                });
            }

            return Ok(category);
        }

        // POST: api/product-categories
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] ProductCategoryRequestDto request)
        {
            var categoryName = request.CategoryName.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return BadRequest(new
                {
                    message = "Tên danh mục không được để trống."
                });
            }

            if (await _service.IsCategoryNameExistsAsync(categoryName))
            {
                return Conflict(new
                {
                    message = "Tên danh mục đã tồn tại."
                });
            }

            try
            {
                var result = await _service.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.CategoryId },
                    result
                );
            }
            catch (Exception)
            {
                return Conflict(new
                {
                    message = "Không thể tạo danh mục. Vui lòng kiểm tra dữ liệu."
                });
            }
        }

        // PUT: api/product-categories/1
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ProductCategoryRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Category ID không hợp lệ."
                });
            }

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy danh mục cần cập nhật."
                });
            }

            var categoryName = request.CategoryName.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return BadRequest(new
                {
                    message = "Tên danh mục không được để trống."
                });
            }

            if (await _service.IsCategoryNameExistsAsync(categoryName, id))
            {
                return Conflict(new
                {
                    message = "Tên danh mục đã được sử dụng."
                });
            }

            var result = await _service.UpdateAsync(id, request);

            return Ok(result);
        }

        // PATCH: api/product-categories/1/status
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdateProductCategoryStatusRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Category ID không hợp lệ."
                });
            }

            var result = await _service.UpdateStatusAsync(id, request.Status);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy danh mục."
                });
            }

            return Ok(result);
        }

        // DELETE: api/product-categories/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Category ID không hợp lệ."
                });
            }

            try
            {
                var isDeleted = await _service.DeleteAsync(id);

                if (!isDeleted)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy danh mục cần xóa."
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
