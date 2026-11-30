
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

        // Get genre IDs that do not exist or are inactive
        Task<List<int>> GetInvalidGenreIdsAsync(List<int> genreIds);

        // Create movie with genres
        Task<Movie> CreateMovieAsync(
            Movie movie,
            List<int> genreIds
        );

        // Update movie and replace its genres
        Task<Movie?> UpdateMovieAsync(
            int id,
            Movie movie,
            List<int> genreIds
        );

        // Delete movie
        Task<bool> DeleteMovieAsync(int id);
    }
}
