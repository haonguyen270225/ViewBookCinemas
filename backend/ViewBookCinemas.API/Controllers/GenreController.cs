
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/genres")]
    public class GenreController : ControllerBase
    {
        private readonly IGenreService _genreService;

        public GenreController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        // Convert Entity to Response DTO
        private static GenreResponseDto MapToResponse(Genre genre)
        {
            return new GenreResponseDto
            {
                GenreId = genre.GenreId,
                GenreName = genre.GenreName,
                Description = genre.Description,
                Status = genre.Status,
                CreatedAt = genre.CreatedAt,
                UpdatedAt = genre.UpdatedAt
            };
        }

        // GET: api/genres
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllGenres()
        {
            var genres = await _genreService.GetAllGenresAsync();

            var response = genres.Select(MapToResponse);

            return Ok(response);
        }

        // GET: api/genres/1
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetGenreById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Genre ID không hợp lệ."
                });
            }

            var genre = await _genreService.GetGenreByIdAsync(id);

            if (genre == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy thể loại."
                });
            }

            return Ok(MapToResponse(genre));
        }

        // POST: api/genres
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateGenre(
            [FromBody] GenreRequestDto request)
        {
            var genreName = request.GenreName.Trim();

            if (string.IsNullOrWhiteSpace(genreName))
            {
                return BadRequest(new
                {
                    message = "Tên thể loại không được để trống."
                });
            }

            var isDuplicate = await _genreService
                .IsGenreNameExistsAsync(genreName);

            if (isDuplicate)
            {
                return Conflict(new
                {
                    message = "Tên thể loại đã tồn tại."
                });
            }

            var genre = new Genre
            {
                GenreName = genreName,
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
                Status = request.Status
            };

            var createdGenre = await _genreService.CreateGenreAsync(genre);

            return CreatedAtAction(
                nameof(GetGenreById),
                new { id = createdGenre.GenreId },
                MapToResponse(createdGenre)
            );
        }

        // PUT: api/genres/1
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateGenre(
            int id,
            [FromBody] GenreRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Genre ID không hợp lệ."
                });
            }

            var genreName = request.GenreName.Trim();

            if (string.IsNullOrWhiteSpace(genreName))
            {
                return BadRequest(new
                {
                    message = "Tên thể loại không được để trống."
                });
            }

            var existingGenre = await _genreService.GetGenreByIdAsync(id);

            if (existingGenre == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy thể loại cần cập nhật."
                });
            }

            var isDuplicate = await _genreService
                .IsGenreNameExistsAsync(genreName, id);

            if (isDuplicate)
            {
                return Conflict(new
                {
                    message = "Tên thể loại đã được sử dụng."
                });
            }

            var genre = new Genre
            {
                GenreName = genreName,
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
                Status = request.Status
            };

            var updatedGenre = await _genreService.UpdateGenreAsync(
                id,
                genre
            );

            if (updatedGenre == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy thể loại cần cập nhật."
                });
            }

            return Ok(MapToResponse(updatedGenre));
        }

        // DELETE: api/genres/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Genre ID không hợp lệ."
                });
            }

            var genre = await _genreService.GetGenreByIdAsync(id);

            if (genre == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy thể loại cần xóa."
                });
            }

            var isInUse = await _genreService.IsGenreInUseAsync(id);

            if (isInUse)
            {
                return Conflict(new
                {
                    message = "Không thể xóa thể loại đang được sử dụng bởi phim."
                });
            }

            var isDeleted = await _genreService.DeleteGenreAsync(id);

            if (!isDeleted)
            {
                return Conflict(new
                {
                    message = "Không thể xóa thể loại này."
                });
            }

            return NoContent();
        }
    }
}
