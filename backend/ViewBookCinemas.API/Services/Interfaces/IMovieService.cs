
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Models.DTOs.MovieVersion;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync();

        Task<Movie?> GetMovieByIdAsync(int id);

        Task<IEnumerable<Movie>> SearchMoviesAsync(string keyword);

        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId);

        Task<IEnumerable<Movie>> GetNowShowingMoviesAsync();

        Task<IEnumerable<Movie>> GetComingSoonMoviesAsync();

        Task<List<int>> GetInvalidGenreIdsAsync(List<int> genreIds);

        Task<Movie> CreateMovieAsync(
            Movie movie,
            List<int> genreIds,
            List<MovieVersionRequestDto> movieVersions
        );

        Task<Movie?> UpdateMovieAsync(
            int id,
            Movie movie,
            List<int> genreIds
        );

        Task<bool> DeleteMovieAsync(int id);
    }
}
