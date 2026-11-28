
using ViewBookCinemas.API.Models.Entities;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IMovieService
    {
        // Get all movies
        Task<IEnumerable<Movie>> GetAllMoviesAsync();

        // Get movie by ID
        Task<Movie?> GetMovieByIdAsync(int id);

        // Search movies by title
        Task<IEnumerable<Movie>> SearchMoviesAsync(string keyword);

        // Get movies by genre
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId);

        // Get now showing movies
        Task<IEnumerable<Movie>> GetNowShowingMoviesAsync();

        // Get coming soon movies
        Task<IEnumerable<Movie>> GetComingSoonMoviesAsync();

        // Create movie
        Task<Movie> CreateMovieAsync(Movie movie);

        // Update movie
        Task<Movie?> UpdateMovieAsync(int id, Movie movie);

        // Delete movie
        Task<bool> DeleteMovieAsync(int id);
    }
}
