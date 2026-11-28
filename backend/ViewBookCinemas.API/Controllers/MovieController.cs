
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MovieController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        // GET: api/movies
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllMovies()
        {
            var movies = await _movieService.GetAllMoviesAsync();

            return Ok(movies);
        }

        // GET: api/movies/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMovieById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Movie ID không hợp lệ."
                });
            }

            var movie = await _movieService.GetMovieByIdAsync(id);

            if (movie == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phim."
                });
            }

            return Ok(movie);
        }

        // GET: api/movies/search?keyword=Avengers
        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchMovies(
            [FromQuery] string? keyword)
        {
            var movies = await _movieService.SearchMoviesAsync(
                keyword ?? string.Empty
            );

            return Ok(movies);
        }

        // GET: api/movies/genre/1
        [HttpGet("genre/{genreId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMoviesByGenre(int genreId)
        {
            if (genreId <= 0)
            {
                return BadRequest(new
                {
                    message = "Genre ID không hợp lệ."
                });
            }

            var movies = await _movieService.GetMoviesByGenreAsync(genreId);

            return Ok(movies);
        }

        // GET: api/movies/now-showing
        [HttpGet("now-showing")]
        [AllowAnonymous]
        public async Task<IActionResult> GetNowShowingMovies()
        {
            var movies = await _movieService.GetNowShowingMoviesAsync();

            return Ok(movies);
        }

        // GET: api/movies/coming-soon
        [HttpGet("coming-soon")]
        [AllowAnonymous]
        public async Task<IActionResult> GetComingSoonMovies()
        {
            var movies = await _movieService.GetComingSoonMoviesAsync();

            return Ok(movies);
        }

        // POST: api/movies
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateMovie(
            [FromBody] Movie movie)
        {
            if (string.IsNullOrWhiteSpace(movie.Title))
            {
                return BadRequest(new
                {
                    message = "Tên phim không được để trống."
                });
            }

            if (movie.DurationMinutes <= 0)
            {
                return BadRequest(new
                {
                    message = "Thời lượng phim phải lớn hơn 0."
                });
            }

            movie.MovieId = 0;

            var createdMovie = await _movieService.CreateMovieAsync(movie);

            return CreatedAtAction(
                nameof(GetMovieById),
                new { id = createdMovie.MovieId },
                createdMovie
            );
        }

        // PUT: api/movies/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateMovie(
            int id,
            [FromBody] Movie movie)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Movie ID không hợp lệ."
                });
            }

            if (string.IsNullOrWhiteSpace(movie.Title))
            {
                return BadRequest(new
                {
                    message = "Tên phim không được để trống."
                });
            }

            if (movie.DurationMinutes <= 0)
            {
                return BadRequest(new
                {
                    message = "Thời lượng phim phải lớn hơn 0."
                });
            }

            var updatedMovie = await _movieService.UpdateMovieAsync(
                id,
                movie
            );

            if (updatedMovie == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phim cần cập nhật."
                });
            }

            return Ok(updatedMovie);
        }

        // DELETE: api/movies/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Movie ID không hợp lệ."
                });
            }

            var isDeleted = await _movieService.DeleteMovieAsync(id);

            if (!isDeleted)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phim cần xóa."
                });
            }

            return NoContent();
        }
    }
}
