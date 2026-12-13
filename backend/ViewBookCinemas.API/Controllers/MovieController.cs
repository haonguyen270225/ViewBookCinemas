
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ViewBookCinemas.API.Models.DTOs;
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

        private static MovieResponseDto MapToResponse(Movie movie)
        {
            return new MovieResponseDto
            {
                MovieId = movie.MovieId,
                Title = movie.Title,
                Description = movie.Description,
                DurationMinutes = movie.DurationMinutes,
                ReleaseDate = movie.ReleaseDate,
                EndDate = movie.EndDate,
                AgeRating = movie.AgeRating,
                Language = movie.Language,
                Director = movie.Director,
                PosterUrl = movie.PosterUrl,
                TrailerUrl = movie.TrailerUrl,
                Status = movie.Status,
                CreatedAt = movie.CreatedAt,
                UpdatedAt = movie.UpdatedAt,

                Genres = movie.MovieGenres
                    .Where(movieGenre => movieGenre.Genre != null)
                    .Select(movieGenre => new MovieGenreResponseDto
                    {
                        GenreId = movieGenre.GenreId,
                        GenreName = movieGenre.Genre.GenreName
                    })
                    .ToList()
            };
        }

        private static Movie MapToEntity(MovieRequestDto request)
        {
            return new Movie
            {
                Title = request.Title.Trim(),
                Description = request.Description,
                DurationMinutes = request.DurationMinutes,
                ReleaseDate = request.ReleaseDate,
                EndDate = request.EndDate,
                AgeRating = request.AgeRating,
                Language = request.Language,
                Director = request.Director,
                PosterUrl = request.PosterUrl,
                TrailerUrl = request.TrailerUrl,
                Status = request.Status.Trim()
            };
        }

        private async Task<IActionResult?> ValidateGenreIdsAsync(
            List<int>? genreIds)
        {
            if (genreIds == null || genreIds.Count == 0)
            {
                return BadRequest(new
                {
                    message = "Vui lòng chọn ít nhất một thể loại."
                });
            }

            if (genreIds.Any(id => id <= 0))
            {
                return BadRequest(new
                {
                    message = "Danh sách Genre ID chứa ID không hợp lệ."
                });
            }

            if (genreIds.Distinct().Count() != genreIds.Count)
            {
                return BadRequest(new
                {
                    message = "Danh sách thể loại không được chứa ID trùng lặp."
                });
            }

            var invalidGenreIds =
                await _movieService.GetInvalidGenreIdsAsync(genreIds);

            if (invalidGenreIds.Count > 0)
            {
                return BadRequest(new
                {
                    message = "Một hoặc nhiều thể loại không tồn tại hoặc đã bị vô hiệu hóa.",
                    invalidGenreIds
                });
            }

            return null;
        }

        private IActionResult? ValidateMovieVersions(
            Models.DTOs.MovieVersion.MovieVersionRequestDto[]? versions)
        {
            if (versions == null || versions.Length == 0)
            {
                return BadRequest(new
                {
                    message = "Vui lòng thêm ít nhất một phiên bản phim."
                });
            }

            foreach (var version in versions)
            {
                if (string.IsNullOrWhiteSpace(version.VersionName) ||
                    string.IsNullOrWhiteSpace(version.AudioLanguage) ||
                    string.IsNullOrWhiteSpace(version.VersionType))
                {
                    return BadRequest(new
                    {
                        message = "Thông tin phiên bản phim chưa đầy đủ."
                    });
                }

                if (version.VersionName.Trim().Length > 100 ||
                    version.AudioLanguage.Trim().Length > 50 ||
                    (version.SubtitleLanguage?.Trim().Length ?? 0) > 50 ||
                    version.VersionType.Trim().Length > 20)
                {
                    return BadRequest(new
                    {
                        message = "Thông tin phiên bản phim vượt quá độ dài cho phép."
                    });
                }
            }

            return null;
        }

        // GET: api/movies
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllMovies()
        {
            var movies = await _movieService.GetAllMoviesAsync();
            return Ok(movies.Select(MapToResponse));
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

            return Ok(MapToResponse(movie));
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

            return Ok(movies.Select(MapToResponse));
        }

        // GET: api/movies/genre/1
        [HttpGet("genre/1")]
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
            return Ok(movies.Select(MapToResponse));
        }

        // GET: api/movies/now-showing
        [HttpGet("now-showing")]
        [AllowAnonymous]
        public async Task<IActionResult> GetNowShowingMovies()
        {
            var movies = await _movieService.GetNowShowingMoviesAsync();
            return Ok(movies.Select(MapToResponse));
        }

        // GET: api/movies/coming-soon
        [HttpGet("coming-soon")]
        [AllowAnonymous]
        public async Task<IActionResult> GetComingSoonMovies()
        {
            var movies = await _movieService.GetComingSoonMoviesAsync();
            return Ok(movies.Select(MapToResponse));
        }

        // POST: api/movies
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateMovie(
            [FromBody] MovieRequestDto request)
        {
            if (request.EndDate.HasValue &&
                request.ReleaseDate.HasValue &&
                request.EndDate < request.ReleaseDate)
            {
                return BadRequest(new
                {
                    message = "Ngày kết thúc không được trước ngày khởi chiếu."
                });
            }

            var genreValidation = await ValidateGenreIdsAsync(
                request.GenreIds
            );

            if (genreValidation != null)
            {
                return genreValidation;
            }

            var versionValidation = ValidateMovieVersions(
                request.MovieVersions?.ToArray()
            );

            if (versionValidation != null)
            {
                return versionValidation;
            }

            var movie = MapToEntity(request);

            var createdMovie = await _movieService.CreateMovieAsync(
                movie,
                request.GenreIds,
                request.MovieVersions
            );

            return CreatedAtAction(
                nameof(GetMovieById),
                new { id = createdMovie.MovieId },
                MapToResponse(createdMovie)
            );
        }

        // PUT: api/movies/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateMovie(
            int id,
            [FromBody] MovieRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Movie ID không hợp lệ."
                });
            }

            if (request.EndDate.HasValue &&
                request.ReleaseDate.HasValue &&
                request.EndDate < request.ReleaseDate)
            {
                return BadRequest(new
                {
                    message = "Ngày kết thúc không được trước ngày khởi chiếu."
                });
            }

            var existingMovie = await _movieService.GetMovieByIdAsync(id);

            if (existingMovie == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phim cần cập nhật."
                });
            }

            var genreValidation = await ValidateGenreIdsAsync(
                request.GenreIds
            );

            if (genreValidation != null)
            {
                return genreValidation;
            }

            var movie = MapToEntity(request);

            var updatedMovie = await _movieService.UpdateMovieAsync(
                id,
                movie,
                request.GenreIds
            );

            if (updatedMovie == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phim cần cập nhật."
                });
            }

            return Ok(MapToResponse(updatedMovie));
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

            try
            {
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
            catch (InvalidOperationException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is SqlException sqlException
                      && sqlException.Number == 547)
            {
                return Conflict(new
                {
                    message =
                        "Không thể xóa phim vì dữ liệu liên quan vẫn đang được sử dụng. " +
                        "Để bảo toàn dữ liệu hệ thống và lịch sử đặt vé, vui lòng chuyển trạng thái phim thành 'Ngừng chiếu'."
                });
            }
        }
    }
}
