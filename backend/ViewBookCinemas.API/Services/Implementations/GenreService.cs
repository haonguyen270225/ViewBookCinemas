
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class GenreService : IGenreService
    {
        private readonly ApplicationDbContext _context;

        public GenreService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all genres
        public async Task<IEnumerable<Genre>> GetAllGenresAsync()
        {
            return await _context.Genres
                .AsNoTracking()
                .OrderBy(genre => genre.GenreName)
                .ToListAsync();
        }

        // Get genre by ID
        public async Task<Genre?> GetGenreByIdAsync(int id)
        {
            return await _context.Genres
                .AsNoTracking()
                .FirstOrDefaultAsync(genre => genre.GenreId == id);
        }

        // Check duplicate genre name
        public async Task<bool> IsGenreNameExistsAsync(
            string genreName,
            int? excludeGenreId = null)
        {
            var query = _context.Genres
                .AsNoTracking()
                .Where(genre => genre.GenreName == genreName);

            if (excludeGenreId.HasValue)
            {
                query = query.Where(
                    genre => genre.GenreId != excludeGenreId.Value
                );
            }

            return await query.AnyAsync();
        }

        // Check whether genre is being used by movies
        public async Task<bool> IsGenreInUseAsync(int id)
        {
            return await _context.MovieGenres
                .AsNoTracking()
                .AnyAsync(movieGenre => movieGenre.GenreId == id);
        }

        // Create genre
        public async Task<Genre> CreateGenreAsync(Genre genre)
        {
            genre.CreatedAt = DateTime.Now;

            _context.Genres.Add(genre);

            await _context.SaveChangesAsync();

            return genre;
        }

        // Update genre
        public async Task<Genre?> UpdateGenreAsync(int id, Genre genre)
        {
            var existingGenre = await _context.Genres
                .FirstOrDefaultAsync(item => item.GenreId == id);

            if (existingGenre == null)
            {
                return null;
            }

            existingGenre.GenreName = genre.GenreName;
            existingGenre.Description = genre.Description;
            existingGenre.Status = genre.Status;
            existingGenre.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return existingGenre;
        }

        // Delete genre
        public async Task<bool> DeleteGenreAsync(int id)
        {
            var genre = await _context.Genres
                .FirstOrDefaultAsync(item => item.GenreId == id);

            if (genre == null)
            {
                return false;
            }

            // Do not delete a genre that is being used by movies.
            var isInUse = await _context.MovieGenres
                .AnyAsync(movieGenre => movieGenre.GenreId == id);

            if (isInUse)
            {
                return false;
            }

            _context.Genres.Remove(genre);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
