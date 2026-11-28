using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.Entities;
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

        // Get all movies
        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .OrderByDescending(movie => movie.CreatedAt)
                .ToListAsync();
        }

        // Get movie by ID
        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .FirstOrDefaultAsync(movie => movie.MovieId == id);
        }

        // Search movies by title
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

        // Get movies by genre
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

        // Get now showing movies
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

        // Get coming soon movies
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

        // Create movie
        public async Task<Movie> CreateMovieAsync(Movie movie)
        {
            movie.CreatedAt = DateTime.Now;

            _context.Movies.Add(movie);

            await _context.SaveChangesAsync();

            return movie;
        }

        // Update movie
        public async Task<Movie?> UpdateMovieAsync(int id, Movie movie)
        {
            var existingMovie = await _context.Movies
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

            await _context.SaveChangesAsync();

            return await GetMovieByIdAsync(id);
        }

        // Delete movie
        public async Task<bool> DeleteMovieAsync(int id)
        {
            var movie = await _context.Movies
                .FirstOrDefaultAsync(item => item.MovieId == id);

            if (movie == null)
            {
                return false;
            }

            // Check whether the movie is referenced by other records
            // before deleting it.

            _context.Movies.Remove(movie);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}