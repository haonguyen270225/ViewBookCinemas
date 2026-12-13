
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Models.DTOs.MovieVersion;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class MovieService : IMovieService
    {
        private readonly ApplicationDbContext _context;

        public MovieService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .OrderByDescending(movie => movie.CreatedAt)
                .ToListAsync();
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .FirstOrDefaultAsync(movie => movie.MovieId == id);
        }

        public async Task<IEnumerable<Movie>> SearchMoviesAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await GetAllMoviesAsync();
            }

            keyword = keyword.Trim();

            return await _context.Movies
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Where(movie => movie.Title.Contains(keyword))
                .OrderBy(movie => movie.Title)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId)
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Where(movie => movie.MovieGenres
                    .Any(movieGenre => movieGenre.GenreId == genreId))
                .OrderBy(movie => movie.Title)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetNowShowingMoviesAsync()
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Where(movie => movie.Status == "NowShowing")
                .OrderBy(movie => movie.ReleaseDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetComingSoonMoviesAsync()
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Where(movie => movie.Status == "ComingSoon")
                .OrderBy(movie => movie.ReleaseDate)
                .ToListAsync();
        }

        public async Task<List<int>> GetInvalidGenreIdsAsync(
            List<int> genreIds)
        {
            var requestedIds = genreIds
                .Distinct()
                .ToList();

            var activeIds = await _context.Genres
                .AsNoTracking()
                .Where(genre =>
                    requestedIds.Contains(genre.GenreId) &&
                    genre.Status)
                .Select(genre => genre.GenreId)
                .ToListAsync();

            return requestedIds
                .Except(activeIds)
                .ToList();
        }

        // Tạo phim, thể loại và phiên bản trong cùng transaction.
        public async Task<Movie> CreateMovieAsync(
            Movie movie,
            List<int> genreIds,
            List<MovieVersionRequestDto> movieVersions)
        {
            if (movieVersions == null || movieVersions.Count == 0)
            {
                throw new InvalidOperationException(
                    "Phim phải có ít nhất một phiên bản."
                );
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                movie.CreatedAt = DateTime.Now;

                movie.MovieGenres = genreIds
                    .Distinct()
                    .Select(genreId => new MovieGenre
                    {
                        GenreId = genreId
                    })
                    .ToList();

                _context.Movies.Add(movie);

                await _context.SaveChangesAsync();

                var versions = movieVersions.Select(version =>
                    new MovieVersion
                    {
                        MovieId = movie.MovieId,
                        VersionName = version.VersionName.Trim(),
                        AudioLanguage = version.AudioLanguage.Trim(),
                        SubtitleLanguage =
                            string.IsNullOrWhiteSpace(version.SubtitleLanguage)
                                ? null
                                : version.SubtitleLanguage.Trim(),
                        VersionType = version.VersionType.Trim(),
                        Status = version.Status,
                        CreatedAt = DateTime.Now
                    }).ToList();

                _context.MovieVersions.AddRange(versions);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetMovieByIdAsync(movie.MovieId)
                    ?? throw new InvalidOperationException(
                        "Không thể tải phim vừa tạo."
                    );
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Movie?> UpdateMovieAsync(
            int id,
            Movie movie,
            List<int> genreIds)
        {
            var existingMovie = await _context.Movies
                .Include(item => item.MovieGenres)
                .FirstOrDefaultAsync(item => item.MovieId == id);

            if (existingMovie == null)
            {
                return null;
            }

            existingMovie.Title = movie.Title;
            existingMovie.Description = movie.Description;
            existingMovie.DurationMinutes = movie.DurationMinutes;
            existingMovie.ReleaseDate = movie.ReleaseDate;
            existingMovie.EndDate = movie.EndDate;
            existingMovie.AgeRating = movie.AgeRating;
            existingMovie.Language = movie.Language;
            existingMovie.Director = movie.Director;
            existingMovie.PosterUrl = movie.PosterUrl;
            existingMovie.TrailerUrl = movie.TrailerUrl;
            existingMovie.Status = movie.Status;
            existingMovie.UpdatedAt = DateTime.Now;

            _context.MovieGenres.RemoveRange(
                existingMovie.MovieGenres
            );

            existingMovie.MovieGenres = genreIds
                .Distinct()
                .Select(genreId => new MovieGenre
                {
                    MovieId = id,
                    GenreId = genreId
                })
                .ToList();

            await _context.SaveChangesAsync();

            return await GetMovieByIdAsync(id);
        }

        // Xóa phim nhưng bảo toàn lịch chiếu và lịch sử nghiệp vụ.
        public async Task<bool> DeleteMovieAsync(int id)
        {
            var movie = await _context.Movies
                .FirstOrDefaultAsync(item => item.MovieId == id);

            if (movie == null)
            {
                return false;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Kiểm tra phim có phiên bản đang được lịch chiếu sử dụng không.
                // Không xóa phiên bản nếu đã có Showtime tham chiếu.
                var hasShowtimes = await _context.Showtimes
                    .AnyAsync(showtime =>
                        _context.MovieVersions.Any(version =>
                            version.MovieId == id &&
                            version.MovieVersionId == showtime.MovieVersionId
                        )
                    );

                if (hasShowtimes)
                {
                    throw new InvalidOperationException(
                        "Không thể xóa phim vì một hoặc nhiều phiên bản của phim đã được sử dụng trong lịch chiếu. " +
                        "Để bảo toàn lịch chiếu và lịch sử đặt vé, vui lòng chuyển trạng thái phim thành 'Ngừng chiếu'."
                    );
                }

                // 2. Xóa liên kết phim - diễn viên.
                var movieActors = await _context.MovieActors
                    .Where(item => item.MovieId == id)
                    .ToListAsync();

                _context.MovieActors.RemoveRange(movieActors);

                // 3. Xóa liên kết phim - thể loại.
                var movieGenres = await _context.MovieGenres
                    .Where(item => item.MovieId == id)
                    .ToListAsync();

                _context.MovieGenres.RemoveRange(movieGenres);

                // 4. Chỉ xóa phiên bản khi không có lịch chiếu tham chiếu.
                var movieVersions = await _context.MovieVersions
                    .Where(item => item.MovieId == id)
                    .ToListAsync();

                _context.MovieVersions.RemoveRange(movieVersions);

                // 5. Xóa phim.
                _context.Movies.Remove(movie);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
