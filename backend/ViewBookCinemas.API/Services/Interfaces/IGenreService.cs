
using ViewBookCinemas.API.Models.Entities;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IGenreService
    {
        // Get all genres
        Task<IEnumerable<Genre>> GetAllGenresAsync();

        // Get genre by ID
        Task<Genre?> GetGenreByIdAsync(int id);

        // Check duplicate genre name
        Task<bool> IsGenreNameExistsAsync(
            string genreName,
            int? excludeGenreId = null
        );

        // Check whether genre is being used by movies
        Task<bool> IsGenreInUseAsync(int id);

        // Create genre
        Task<Genre> CreateGenreAsync(Genre genre);

        // Update genre
        Task<Genre?> UpdateGenreAsync(int id, Genre genre);

        // Delete genre
        Task<bool> DeleteGenreAsync(int id);
    }
}
