
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Cinema;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class CinemaService : ICinemaService
    {
        private readonly ApplicationDbContext _context;

        public CinemaService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all cinemas
        public async Task<List<CinemaResponseDto>> GetAllCinemasAsync(
            string? keyword = null
        )
        {
            var query = _context.Cinemas.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(cinema =>
                    cinema.CinemaName.Contains(keyword) ||
                    cinema.Address.Contains(keyword) ||
                    cinema.Province.Contains(keyword) ||
                    (cinema.District != null &&
                     cinema.District.Contains(keyword))
                );
            }

            var cinemas = await query
                .OrderBy(cinema => cinema.CinemaName)
                .ToListAsync();

            return cinemas.Select(MapToResponse).ToList();
        }

        // Get cinema by ID
        public async Task<CinemaResponseDto?> GetCinemaByIdAsync(
            int cinemaId
        )
        {
            var cinema = await _context.Cinemas
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.CinemaId == cinemaId
                );

            return cinema == null ? null : MapToResponse(cinema);
        }

        // Check duplicate cinema name
        public async Task<bool> IsCinemaNameExistsAsync(
            string cinemaName,
            int? excludeCinemaId = null
        )
        {
            var normalizedName = cinemaName.Trim().ToLower();

            var query = _context.Cinemas
                .AsNoTracking()
                .Where(cinema =>
                    cinema.CinemaName.ToLower() == normalizedName
                );

            if (excludeCinemaId.HasValue)
            {
                query = query.Where(
                    cinema => cinema.CinemaId != excludeCinemaId.Value
                );
            }

            return await query.AnyAsync();
        }

        // Check whether cinema has rooms
        public async Task<bool> IsCinemaInUseAsync(int cinemaId)
        {
            return await _context.CinemaRooms
                .AnyAsync(room => room.CinemaId == cinemaId);
        }

        // Create cinema
        public async Task<CinemaResponseDto> CreateCinemaAsync(
            CinemaRequestDto request
        )
        {
            var cinema = new Cinema
            {
                CinemaName = request.CinemaName.Trim(),
                Address = request.Address.Trim(),
                Province = request.Province.Trim(),
                District = NormalizeText(request.District),
                Ward = NormalizeText(request.Ward),
                PhoneNumber = NormalizeText(request.PhoneNumber),
                Email = NormalizeText(request.Email),
                Description = NormalizeText(request.Description),
                ImageUrl = NormalizeText(request.ImageUrl),
                OpeningTime = ParseTime(request.OpeningTime),
                ClosingTime = ParseTime(request.ClosingTime),
                Status = request.Status.Trim(),
                CreatedAt = DateTime.Now
            };

            _context.Cinemas.Add(cinema);

            await _context.SaveChangesAsync();

            return MapToResponse(cinema);
        }

        // Update cinema
        public async Task<CinemaResponseDto?> UpdateCinemaAsync(
            int cinemaId,
            CinemaRequestDto request
        )
        {
            var cinema = await _context.Cinemas
                .FirstOrDefaultAsync(
                    item => item.CinemaId == cinemaId
                );

            if (cinema == null)
            {
                return null;
            }

            cinema.CinemaName = request.CinemaName.Trim();
            cinema.Address = request.Address.Trim();
            cinema.Province = request.Province.Trim();
            cinema.District = NormalizeText(request.District);
            cinema.Ward = NormalizeText(request.Ward);
            cinema.PhoneNumber = NormalizeText(request.PhoneNumber);
            cinema.Email = NormalizeText(request.Email);
            cinema.Description = NormalizeText(request.Description);
            cinema.ImageUrl = NormalizeText(request.ImageUrl);
            cinema.OpeningTime = ParseTime(request.OpeningTime);
            cinema.ClosingTime = ParseTime(request.ClosingTime);
            cinema.Status = request.Status.Trim();
            cinema.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(cinema);
        }

        // Delete cinema
        public async Task<bool> DeleteCinemaAsync(int cinemaId)
        {
            var cinema = await _context.Cinemas
                .FirstOrDefaultAsync(
                    item => item.CinemaId == cinemaId
                );

            if (cinema == null)
            {
                return false;
            }

            _context.Cinemas.Remove(cinema);

            await _context.SaveChangesAsync();

            return true;
        }

        // Convert Entity to Response DTO
        private static CinemaResponseDto MapToResponse(Cinema cinema)
        {
            return new CinemaResponseDto
            {
                CinemaId = cinema.CinemaId,
                CinemaName = cinema.CinemaName,
                Address = cinema.Address,
                Province = cinema.Province,
                District = cinema.District,
                Ward = cinema.Ward,
                PhoneNumber = cinema.PhoneNumber,
                Email = cinema.Email,
                Description = cinema.Description,
                ImageUrl = cinema.ImageUrl,
                OpeningTime = cinema.OpeningTime?.ToString("HH:mm"),
                ClosingTime = cinema.ClosingTime?.ToString("HH:mm"),
                Status = cinema.Status,
                CreatedAt = cinema.CreatedAt,
                UpdatedAt = cinema.UpdatedAt
            };
        }

        private static string? NormalizeText(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        private static TimeOnly? ParseTime(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return TimeOnly.Parse(
                value,
                CultureInfo.InvariantCulture
            );
        }
    }
}
