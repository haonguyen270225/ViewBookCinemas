
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Seat;
using ViewBookCinemas.API.Models.Entities;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/seats")]
    public class SeatController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SeatController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/seats
        // GET: api/seats?roomId=1
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<SeatResponseDto>>> GetSeats(
            [FromQuery] int? roomId,
            CancellationToken cancellationToken)
        {
            if (roomId.HasValue && roomId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "Mã phòng chiếu không hợp lệ."
                });
            }

            if (roomId.HasValue)
            {
                var roomExists = await _context.CinemaRooms
                    .AnyAsync(
                        room => room.RoomId == roomId.Value,
                        cancellationToken
                    );

                if (!roomExists)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy phòng chiếu."
                    });
                }
            }

            var query =
                from seat in _context.Seats.AsNoTracking()

                join seatType in _context.SeatTypes.AsNoTracking()
                    on seat.SeatTypeId equals seatType.SeatTypeId

                select new
                {
                    Seat = seat,
                    SeatType = seatType
                };

            if (roomId.HasValue)
            {
                query = query.Where(item =>
                    item.Seat.RoomId == roomId.Value
                );
            }

            var seats = await query
                .OrderBy(item => item.Seat.RoomId)
                .ThenBy(item => item.Seat.SeatRow)
                .ThenBy(item => item.Seat.SeatNumber)
                .Select(item => new SeatResponseDto
                {
                    SeatId = item.Seat.SeatId,
                    RoomId = item.Seat.RoomId,

                    SeatTypeId = item.Seat.SeatTypeId,
                    SeatTypeName = item.SeatType.SeatTypeName,
                    AdditionalPrice = item.SeatType.AdditionalPrice,

                    SeatRow = item.Seat.SeatRow,
                    SeatNumber = item.Seat.SeatNumber,

                    SeatCode =
                        item.Seat.SeatRow +
                        item.Seat.SeatNumber.ToString(),

                    Status = item.Seat.Status,

                    CreatedAt = item.Seat.CreatedAt,
                    UpdatedAt = item.Seat.UpdatedAt
                })
                .ToListAsync(cancellationToken);

            return Ok(seats);
        }

        // GET: api/seats/1
        [HttpGet("{seatId:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<SeatResponseDto>> GetSeatById(
            int seatId,
            CancellationToken cancellationToken)
        {
            if (seatId <= 0)
            {
                return BadRequest(new
                {
                    message = "Mã ghế không hợp lệ."
                });
            }

            var seat = await (
                from item in _context.Seats.AsNoTracking()

                join seatType in _context.SeatTypes.AsNoTracking()
                    on item.SeatTypeId equals seatType.SeatTypeId

                where item.SeatId == seatId

                select new SeatResponseDto
                {
                    SeatId = item.SeatId,
                    RoomId = item.RoomId,

                    SeatTypeId = item.SeatTypeId,
                    SeatTypeName = seatType.SeatTypeName,
                    AdditionalPrice = seatType.AdditionalPrice,

                    SeatRow = item.SeatRow,
                    SeatNumber = item.SeatNumber,

                    SeatCode =
                        item.SeatRow +
                        item.SeatNumber.ToString(),

                    Status = item.Status,

                    CreatedAt = item.CreatedAt,
                    UpdatedAt = item.UpdatedAt
                }
            ).FirstOrDefaultAsync(cancellationToken);

            if (seat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy ghế."
                });
            }

            return Ok(seat);
        }

        // PUT: api/seats/1
        [HttpPut("{seatId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SeatResponseDto>> UpdateSeat(
            int seatId,
            [FromBody] UpdateSeatRequestDto request,
            CancellationToken cancellationToken)
        {
            if (seatId <= 0)
            {
                return BadRequest(new
                {
                    message = "Mã ghế không hợp lệ."
                });
            }

            var seat = await _context.Seats
                .FirstOrDefaultAsync(
                    item => item.SeatId == seatId,
                    cancellationToken
                );

            if (seat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy ghế cần cập nhật."
                });
            }

            var seatType = await _context.SeatTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item =>
                        item.SeatTypeId == request.SeatTypeId &&
                        item.Status,
                    cancellationToken
                );

            if (seatType == null)
            {
                return BadRequest(new
                {
                    message = "Loại ghế không tồn tại hoặc đang ngừng hoạt động."
                });
            }

            if (request.Status != "Active" &&
                request.Status != "Inactive")
            {
                return BadRequest(new
                {
                    message = "Trạng thái ghế không hợp lệ."
                });
            }

            seat.SeatTypeId = request.SeatTypeId;
            seat.Status = request.Status;
            seat.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new SeatResponseDto
            {
                SeatId = seat.SeatId,
                RoomId = seat.RoomId,

                SeatTypeId = seat.SeatTypeId,
                SeatTypeName = seatType.SeatTypeName,
                AdditionalPrice = seatType.AdditionalPrice,

                SeatRow = seat.SeatRow,
                SeatNumber = seat.SeatNumber,

                SeatCode =
                    seat.SeatRow +
                    seat.SeatNumber.ToString(),

                Status = seat.Status,

                CreatedAt = seat.CreatedAt,
                UpdatedAt = seat.UpdatedAt
            };

            return Ok(response);
        }
    }
}
