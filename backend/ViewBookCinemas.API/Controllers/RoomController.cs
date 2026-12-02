
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Room;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/rooms")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // GET: api/rooms
        // GET: api/rooms?cinemaId=1
        // GET: api/rooms?keyword=Phòng 01
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<RoomResponseDto>>> GetAllRooms(
            [FromQuery] int? cinemaId,
            [FromQuery] string? keyword
        )
        {
            var rooms = await _roomService.GetAllRoomsAsync(
                cinemaId,
                keyword
            );

            return Ok(rooms);
        }

        // GET: api/rooms/1
        [HttpGet("{roomId:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<RoomResponseDto>> GetRoomById(
            int roomId
        )
        {
            var room = await _roomService.GetRoomByIdAsync(roomId);

            if (room == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phòng chiếu."
                });
            }

            return Ok(room);
        }

        // POST: api/rooms
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RoomResponseDto>> CreateRoom(
            [FromBody] RoomRequestDto request
        )
        {
            var isDuplicate =
                await _roomService.IsRoomNameExistsAsync(
                    request.CinemaId,
                    request.RoomName
                );

            if (isDuplicate)
            {
                return Conflict(new
                {
                    message = "Tên phòng chiếu này đã tồn tại trong rạp."
                });
            }

            try
            {
                var room = await _roomService.CreateRoomAsync(request);

                return CreatedAtAction(
                    nameof(GetRoomById),
                    new { roomId = room.RoomId },
                    room
                );
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/rooms/1
        [HttpPut("{roomId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RoomResponseDto>> UpdateRoom(
            int roomId,
            [FromBody] RoomRequestDto request
        )
        {
            var existingRoom =
                await _roomService.GetRoomByIdAsync(roomId);

            if (existingRoom == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phòng chiếu."
                });
            }

            var isDuplicate =
                await _roomService.IsRoomNameExistsAsync(
                    request.CinemaId,
                    request.RoomName,
                    roomId
                );

            if (isDuplicate)
            {
                return Conflict(new
                {
                    message = "Tên phòng chiếu này đã tồn tại trong rạp."
                });
            }

            try
            {
                var room = await _roomService.UpdateRoomAsync(
                    roomId,
                    request
                );

                if (room == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy phòng chiếu."
                    });
                }

                return Ok(room);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/rooms/1
        [HttpDelete("{roomId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteRoom(int roomId)
        {
            var room = await _roomService.GetRoomByIdAsync(roomId);

            if (room == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy phòng chiếu."
                });
            }

            var isInUse =
                await _roomService.IsRoomInUseAsync(roomId);

            if (isInUse)
            {
                return Conflict(new
                {
                    message = "Không thể xóa phòng chiếu vì phòng đang có dữ liệu ghế hoặc lịch chiếu liên quan."
                });
            }

            var isDeleted =
                await _roomService.DeleteRoomAsync(roomId);

            if (!isDeleted)
            {
                return Conflict(new
                {
                    message = "Không thể xóa phòng chiếu. Vui lòng kiểm tra lại dữ liệu liên quan."
                });
            }

            return Ok(new
            {
                message = "Xóa phòng chiếu thành công."
            });
        }
    }
}
