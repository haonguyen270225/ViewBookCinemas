
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Room;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly ApplicationDbContext _context;

        public RoomService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all rooms
        public async Task<List<RoomResponseDto>> GetAllRoomsAsync(
            int? cinemaId = null,
            string? keyword = null
        )
        {
            var query = _context.CinemaRooms.AsNoTracking();

            if (cinemaId.HasValue)
            {
                query = query.Where(
                    room => room.CinemaId == cinemaId.Value
                );
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(room =>
                    room.RoomName.Contains(keyword) ||
                    (room.RoomType != null &&
                     room.RoomType.Contains(keyword)) ||
                    room.Status.Contains(keyword)
                );
            }

            var rooms = await query
                .OrderBy(room => room.CinemaId)
                .ThenBy(room => room.RoomName)
                .ToListAsync();

            return rooms.Select(MapToResponse).ToList();
        }

        // Get room by ID
        public async Task<RoomResponseDto?> GetRoomByIdAsync(
            int roomId
        )
        {
            var room = await _context.CinemaRooms
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.RoomId == roomId
                );

            return room == null
                ? null
                : MapToResponse(room);
        }

        // Check duplicate room name within the same cinema
        public async Task<bool> IsRoomNameExistsAsync(
            int cinemaId,
            string roomName,
            int? excludeRoomId = null
        )
        {
            var normalizedName = roomName.Trim().ToLower();

            var query = _context.CinemaRooms
                .AsNoTracking()
                .Where(room =>
                    room.CinemaId == cinemaId &&
                    room.RoomName.ToLower() == normalizedName
                );

            if (excludeRoomId.HasValue)
            {
                query = query.Where(
                    room => room.RoomId != excludeRoomId.Value
                );
            }

            return await query.AnyAsync();
        }

        // Check whether room has seats or showtimes

        public async Task<bool> IsRoomInUseAsync(int roomId)
        {
            var seatCount = await _context.Database
                .SqlQuery<int>(
                    $"SELECT COUNT(*) AS [Value] FROM dbo.Seats WHERE RoomId = {roomId}"
                )
                .SingleAsync();

            if (seatCount > 0)
            {
                return true;
            }

            var showtimeCount = await _context.Database
                .SqlQuery<int>(
                    $"SELECT COUNT(*) AS [Value] FROM dbo.Showtimes WHERE RoomId = {roomId}"
                )
                .SingleAsync();

            return showtimeCount > 0;
        }


        // Create room
        public async Task<RoomResponseDto> CreateRoomAsync(
            RoomRequestDto request
        )
        {
            await ValidateRoomRequestAsync(request);

            var room = new CinemaRoom
            {
                CinemaId = request.CinemaId,
                RoomName = request.RoomName.Trim(),
                RoomType = NormalizeRoomType(request.RoomType),
                Capacity = request.Capacity,
                Status = request.Status.Trim(),
                CreatedAt = DateTime.Now
            };

            _context.CinemaRooms.Add(room);

            await _context.SaveChangesAsync();

            return MapToResponse(room);
        }

        // Update room
        public async Task<RoomResponseDto?> UpdateRoomAsync(
            int roomId,
            RoomRequestDto request
        )
        {
            var room = await _context.CinemaRooms
                .FirstOrDefaultAsync(
                    item => item.RoomId == roomId
                );

            if (room == null)
            {
                return null;
            }

            await ValidateRoomRequestAsync(
                request,
                excludeRoomId: roomId
            );

            // Do not change the room's capacity when it already
            // has seats whose records depend on the existing capacity.
            if (room.Capacity != request.Capacity)
            {
                var seatCount = await _context.Database
    .SqlQuery<int>(
        $"SELECT COUNT(*) AS [Value] FROM dbo.Seats WHERE RoomId = {roomId}"
    )
    .SingleAsync();

                if (seatCount > 0)
                {
                    throw new InvalidOperationException(
                        "Không thể thay đổi sức chứa vì phòng đã có dữ liệu ghế."
                    );
                }
            }

            room.CinemaId = request.CinemaId;
            room.RoomName = request.RoomName.Trim();
            room.RoomType = NormalizeRoomType(request.RoomType);
            room.Capacity = request.Capacity;
            room.Status = request.Status.Trim();
            room.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToResponse(room);
        }

        // Delete room
        public async Task<bool> DeleteRoomAsync(int roomId)
        {
            var room = await _context.CinemaRooms
                .FirstOrDefaultAsync(
                    item => item.RoomId == roomId
                );

            if (room == null)
            {
                return false;
            }

            if (await IsRoomInUseAsync(roomId))
            {
                return false;
            }

            _context.CinemaRooms.Remove(room);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                // The database foreign keys provide a final safeguard
                // if related data is added between the check and deletion.
                return false;
            }
        }

        // Validate room request
        private async Task ValidateRoomRequestAsync(
            RoomRequestDto request,
            int? excludeRoomId = null
        )
        {
            var cinema = await _context.Cinemas
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.CinemaId == request.CinemaId
                );

            if (cinema == null)
            {
                throw new InvalidOperationException(
                    "Rạp chiếu không tồn tại."
                );
            }

            if (!string.Equals(
                cinema.Status,
                "Active",
                StringComparison.OrdinalIgnoreCase
            ))
            {
                throw new InvalidOperationException(
                    "Không thể tạo hoặc cập nhật phòng cho rạp đang ngừng hoạt động."
                );
            }

            if (string.IsNullOrWhiteSpace(request.RoomName))
            {
                throw new InvalidOperationException(
                    "Tên phòng không được để trống."
                );
            }

            var roomType = NormalizeRoomType(request.RoomType);

            var expectedCapacity = roomType switch
            {
                "Standard" => 100,
                "VIP" => 80,
                "IMAX" => 150,
                _ => throw new InvalidOperationException(
                    "Loại phòng không hợp lệ."
                )
            };

            if (request.Capacity != expectedCapacity)
            {
                throw new InvalidOperationException(
                    $"Sức chứa của phòng {roomType} phải là {expectedCapacity} ghế."
                );
            }

            if (!string.Equals(
                request.Status,
                "Active",
                StringComparison.OrdinalIgnoreCase
            ) &&
                !string.Equals(
                    request.Status,
                    "Inactive",
                    StringComparison.OrdinalIgnoreCase
                ))
            {
                throw new InvalidOperationException(
                    "Trạng thái phòng không hợp lệ."
                );
            }

            var isDuplicate = await IsRoomNameExistsAsync(
                request.CinemaId,
                request.RoomName,
                excludeRoomId
            );

            if (isDuplicate)
            {
                throw new InvalidOperationException(
                    "Tên phòng đã tồn tại trong rạp này."
                );
            }
        }

        // Normalize room type
        private static string NormalizeRoomType(string? roomType)
        {
            if (string.IsNullOrWhiteSpace(roomType))
            {
                return string.Empty;
            }

            return roomType.Trim().ToUpperInvariant() switch
            {
                "STANDARD" => "Standard",
                "VIP" => "VIP",
                "IMAX" => "IMAX",
                _ => roomType.Trim()
            };
        }

        // Convert Entity to Response DTO
        private static RoomResponseDto MapToResponse(
            CinemaRoom room
        )
        {
            return new RoomResponseDto
            {
                RoomId = room.RoomId,
                CinemaId = room.CinemaId,
                RoomName = room.RoomName,
                RoomType = room.RoomType,
                Capacity = room.Capacity,
                Status = room.Status,
                CreatedAt = room.CreatedAt,
                UpdatedAt = room.UpdatedAt
            };
        }
    }
}
