using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.MovieVersion;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/movie-versions")]
    public class MovieVersionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MovieVersionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/movie-versions
        // GET: api/movie-versions?movieId=1
        // GET: api/movie-versions?movieId=1&activeOnly=false
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<MovieVersionResponseDto>>> GetMovieVersions(
            [FromQuery] int? movieId,
            [FromQuery] bool activeOnly = true
        )
        {
            if (movieId.HasValue && movieId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "Movie ID không hợp lệ."
                });
            }

            var query = _context.MovieVersions
                .AsNoTracking()
                .AsQueryable();

            if (movieId.HasValue)
            {
                query = query.Where(item =>
                    item.MovieId == movieId.Value
                );
            }

            if (activeOnly)
            {
                query = query.Where(item => item.Status);
            }

            var versions = await query
                .OrderBy(item => item.MovieId)
                .ThenBy(item => item.MovieVersionId)
                .Select(item => new MovieVersionResponseDto
                {
                    MovieVersionId = item.MovieVersionId,
                    MovieId = item.MovieId,
                    VersionName = item.VersionName,
                    AudioLanguage = item.AudioLanguage,
                    SubtitleLanguage = item.SubtitleLanguage,
                    VersionType = item.VersionType,
                    Status = item.Status
                })
                .ToListAsync();

            return Ok(versions);
        }
    }
}