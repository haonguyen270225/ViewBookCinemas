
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

        // Create room and generate seats
        public async Task<RoomResponseDto> CreateRoomAsync(
            RoomRequestDto request
        )
        {
            await ValidateRoomRequestAsync(request);

            // Get seat type IDs from database.
            var seatTypes = await _context.SeatTypes
                .AsNoTracking()
                .Where(seatType =>
                    seatType.Status &&
                    (
                        seatType.SeatTypeName == "Ghế thường" ||
                        seatType.SeatTypeName == "Ghế VIP" ||
                        seatType.SeatTypeName == "Ghế đôi"
                    )
                )
                .ToListAsync();

            var seatTypeIds = seatTypes.ToDictionary(
                seatType => seatType.SeatTypeName,
                seatType => seatType.SeatTypeId
            );

            // Ensure all required seat types exist and are active.
            var requiredSeatTypes = new[]
            {
                "Ghế thường",
                "Ghế VIP",
                "Ghế đôi"
            };

            var missingSeatTypes = requiredSeatTypes
                .Where(name => !seatTypeIds.ContainsKey(name))
                .ToList();

            if (missingSeatTypes.Count > 0)
            {
                throw new InvalidOperationException(
                    "Không tìm thấy hoặc loại ghế đang ngừng hoạt động: " +
                    string.Join(", ", missingSeatTypes)
                );
            }

            // Use one transaction for room and seat creation.
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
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

                // Save room first to obtain generated RoomId.
                await _context.SaveChangesAsync();

                // Generate seats based on room type.
                var seats = GenerateSeats(
                    room.RoomId,
                    room.RoomType!,
                    seatTypeIds
                );

                _context.Seats.AddRange(seats);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return MapToResponse(room);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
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

            // Do not change capacity when the room already has seats.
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
                // Database foreign keys provide a final safeguard.
                return false;
            }
        }

        // Generate seats based on room type
        private static List<Seat> GenerateSeats(
            int roomId,
            string roomType,
            Dictionary<string, int> seatTypeIds
        )
        {
            var seats = new List<Seat>();

            var rowCount = roomType == "VIP" ? 8 : 10;

            var seatsPerRow = roomType == "IMAX" ? 15 : 10;

            for (var rowIndex = 0; rowIndex < rowCount; rowIndex++)
            {
                var seatRow = ((char)('A' + rowIndex)).ToString();

                string seatTypeName;

                if (roomType == "VIP")
                {
                    seatTypeName = "Ghế VIP";
                }
                else if (rowIndex <= 5)
                {
                    seatTypeName = "Ghế thường";
                }
                else if (rowIndex <= 7)
                {
                    seatTypeName = "Ghế VIP";
                }
                else
                {
                    seatTypeName = "Ghế đôi";
                }

                var seatTypeId = seatTypeIds[seatTypeName];

                for (var seatNumber = 1;
                     seatNumber <= seatsPerRow;
                     seatNumber++)
                {
                    seats.Add(new Seat
                    {
                        RoomId = roomId,
                        SeatTypeId = seatTypeId,
                        SeatRow = seatRow,
                        SeatNumber = seatNumber,
                        Status = "Active",
                        CreatedAt = DateTime.Now
                    });
                }
            }

            return seats;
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
