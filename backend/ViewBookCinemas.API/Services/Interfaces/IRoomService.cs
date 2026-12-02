
using ViewBookCinemas.API.Models.DTOs.Room;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface IRoomService
    {
        Task<List<RoomResponseDto>> GetAllRoomsAsync(
            int? cinemaId = null,
            string? keyword = null
        );

        Task<RoomResponseDto?> GetRoomByIdAsync(int roomId);

        Task<bool> IsRoomNameExistsAsync(
            int cinemaId,
            string roomName,
            int? excludeRoomId = null
        );

        Task<bool> IsRoomInUseAsync(int roomId);

        Task<RoomResponseDto> CreateRoomAsync(
            RoomRequestDto request
        );

        Task<RoomResponseDto?> UpdateRoomAsync(
            int roomId,
            RoomRequestDto request
        );

        Task<bool> DeleteRoomAsync(int roomId);
    }
}
