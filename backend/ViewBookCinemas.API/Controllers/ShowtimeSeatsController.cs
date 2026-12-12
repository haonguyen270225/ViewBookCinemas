using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/showtimes/{showtimeId:int}/seats")]
    public class ShowtimeSeatsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShowtimeSeatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetSeatsByShowtime(
            int showtimeId,
            CancellationToken cancellationToken)
        {
            if (showtimeId <= 0)
            {
                return BadRequest(new
                {
                    message = "ShowtimeId không hợp lệ."
                });
            }

            var showtime = await _context.Showtimes
                .AsNoTracking()
                .Where(item => item.ShowtimeId == showtimeId)
                .Select(item => new
                {
                    item.ShowtimeId,
                    item.RoomId,
                    item.BasePrice,
                    item.Status,
                    item.StartTime
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (showtime == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy suất chiếu."
                });
            }

            var now = DateTime.Now;

            var seats = await (
                from showtimeSeat in _context.ShowtimeSeats.AsNoTracking()

                join seat in _context.Seats.AsNoTracking()
                    on showtimeSeat.SeatId equals seat.SeatId

                join seatType in _context.SeatTypes.AsNoTracking()
                    on seat.SeatTypeId equals seatType.SeatTypeId

                where showtimeSeat.ShowtimeId == showtimeId &&
                      seat.RoomId == showtime.RoomId &&
                      seat.Status == "Active" &&
                      seatType.Status

                orderby seat.SeatRow, seat.SeatNumber

                select new
                {
                    seat.SeatId,
                    seat.SeatTypeId,
                    seatType.SeatTypeName,
                    seatType.AdditionalPrice,
                    seat.SeatRow,
                    seat.SeatNumber,
                    SeatStatus = showtimeSeat.SeatStatus,
                    showtimeSeat.HoldExpiredAt
                }
            ).ToListAsync(cancellationToken);

            if (seats.Count == 0)
            {
                return Conflict(new
                {
                    message = "Sơ đồ ghế của suất chiếu chưa được khởi tạo trong hệ thống."
                });
            }

            var result = seats.Select(seat =>
            {
                var isExpiredHold =
                    seat.SeatStatus == "Held" &&
                    seat.HoldExpiredAt.HasValue &&
                    seat.HoldExpiredAt.Value <= now;

                var isAvailable =
                    seat.SeatStatus == "Available" ||
                    isExpiredHold;

                return new
                {
                    seatId = seat.SeatId,
                    seatTypeId = seat.SeatTypeId,
                    seatTypeName = seat.SeatTypeName,
                    additionalPrice = seat.AdditionalPrice,
                    seatRow = seat.SeatRow,
                    seatNumber = seat.SeatNumber,
                    seatCode = $"{seat.SeatRow}{seat.SeatNumber}",
                    seatStatus = isExpiredHold
                        ? "Available"
                        : seat.SeatStatus,
                    isAvailable,
                    totalPrice = showtime.BasePrice +
                                 seat.AdditionalPrice
                };
            }).ToList();

            return Ok(new
            {
                showtimeId = showtime.ShowtimeId,
                roomId = showtime.RoomId,
                basePrice = showtime.BasePrice,
                seats = result
            });
        }
    }
}
