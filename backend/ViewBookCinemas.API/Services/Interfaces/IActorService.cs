
using ViewBookCinemas.API.Models.DTOs.Actor;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IActorService
    {
        Task<List<ActorResponseDto>> GetAllActorsAsync(string? keyword = null);

        Task<ActorResponseDto?> GetActorByIdAsync(int actorId);

        Task<List<ActorMovieResponseDto>> GetMoviesByActorAsync(int actorId);

        Task<ActorResponseDto> CreateActorAsync(ActorRequestDto request);

        Task<ActorResponseDto?> UpdateActorAsync(
            int actorId,
            ActorRequestDto request
        );

        Task<bool> IsActorInUseAsync(int actorId);

        Task<bool> DeleteActorAsync(int actorId);
    }
}
