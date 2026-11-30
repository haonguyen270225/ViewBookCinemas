
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Actor;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class ActorService : IActorService
    {
        private readonly ApplicationDbContext _context;

        public ActorService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<List<ActorResponseDto>> GetAllActorsAsync(
            string? keyword = null
        )
        {
            var query = _context.Actors.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(actor =>
                    actor.FullName.Contains(keyword)
                );
            }

            var actors = await query
                .OrderBy(actor => actor.FullName)
                .ToListAsync();

            return actors
                .Select(MapToResponse)
                .ToList();
        }


        public async Task<ActorResponseDto?> GetActorByIdAsync(int actorId)
        {
            var actor = await _context.Actors
                .AsNoTracking()
                .FirstOrDefaultAsync(actor => actor.ActorId == actorId);

            return actor == null ? null : MapToResponse(actor);
        }

        public async Task<List<ActorMovieResponseDto>> GetMoviesByActorAsync(
            int actorId
        )
        {
            return await _context.MovieActors
                .AsNoTracking()
                .Where(movieActor => movieActor.ActorId == actorId)
                .OrderBy(movieActor => movieActor.DisplayOrder)
                .Select(movieActor => new ActorMovieResponseDto
                {
                    MovieId = movieActor.MovieId,
                    Title = movieActor.Movie.Title,
                    PosterUrl = movieActor.Movie.PosterUrl,
                    CharacterName = movieActor.CharacterName,
                    RoleType = movieActor.RoleType,
                    DisplayOrder = movieActor.DisplayOrder
                })
                .ToListAsync();
        }

        public async Task<ActorResponseDto> CreateActorAsync(
            ActorRequestDto request
        )
        {
            var actor = new Actor
            {
                FullName = request.FullName.Trim(),
                Biography = request.Biography,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                Nationality = request.Nationality,
                AvatarUrl = request.AvatarUrl,
                Status = request.Status.Trim(),
                CreatedAt = DateTime.Now
            };

            _context.Actors.Add(actor);

            await _context.SaveChangesAsync();

            return MapToResponse(actor);
        }

        public async Task<ActorResponseDto?> UpdateActorAsync(
            int actorId,
            ActorRequestDto request
        )
        {
            var actor = await _context.Actors
                .FirstOrDefaultAsync(actor => actor.ActorId == actorId);

            if (actor == null)
            {
                return null;
            }

            actor.FullName = request.FullName.Trim();
            actor.Biography = request.Biography;
            actor.DateOfBirth = request.DateOfBirth;
            actor.Gender = request.Gender;
            actor.Nationality = request.Nationality;
            actor.AvatarUrl = request.AvatarUrl;
            actor.Status = request.Status.Trim();
            actor.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(actor);
        }

        public async Task<bool> IsActorInUseAsync(int actorId)
        {
            return await _context.MovieActors
                .AnyAsync(movieActor => movieActor.ActorId == actorId);
        }

        public async Task<bool> DeleteActorAsync(int actorId)
        {
            var actor = await _context.Actors
                .FirstOrDefaultAsync(actor => actor.ActorId == actorId);

            if (actor == null)
            {
                return false;
            }

            _context.Actors.Remove(actor);

            await _context.SaveChangesAsync();

            return true;
        }

        private static ActorResponseDto MapToResponse(Actor actor)
        {
            return new ActorResponseDto
            {
                ActorId = actor.ActorId,
                FullName = actor.FullName,
                Biography = actor.Biography,
                DateOfBirth = actor.DateOfBirth,
                Gender = actor.Gender,
                Nationality = actor.Nationality,
                AvatarUrl = actor.AvatarUrl,
                Status = actor.Status,
                CreatedAt = actor.CreatedAt,
                UpdatedAt = actor.UpdatedAt
            };
        }
    }
}
