using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Ticket;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;

        public TicketService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách vé và áp dụng bộ lọc Admin.
        public async Task<List<TicketResponseDto>> GetAllTicketsAsync(
            string? keyword = null,
            string? ticketStatus = null,
            int? cinemaId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null
        )
        {
            var query = BuildTicketQuery();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var search = keyword.Trim();

                query = query.Where(ticket =>
                    ticket.TicketCode.Contains(search) ||
                    ticket.BookingCode.Contains(search) ||
                    ticket.Movie.Title.Contains(search) ||
                    ticket.Cinema.Name.Contains(search) ||
                    ticket.Room.RoomName.Contains(search) ||
                    ticket.Seat.SeatCode.Contains(search)
                );
            }

            if (!string.IsNullOrWhiteSpace(ticketStatus))
            {
                var status = NormalizeStatus(ticketStatus);

                query = query.Where(ticket =>
                    ticket.TicketStatus == status
                );
            }

            if (cinemaId.HasValue)
            {
                query = query.Where(ticket =>
                    ticket.Cinema.CinemaId == cinemaId.Value
                );
            }

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;

                query = query.Where(ticket =>
                    ticket.Showtime.StartTime >= startDate
                );
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);

                query = query.Where(ticket =>
                    ticket.Showtime.StartTime < endDate
                );
            }

            return await query
                .OrderByDescending(ticket => ticket.IssuedAt)
                .ThenByDescending(ticket => ticket.TicketId)
                .ToListAsync();
        }

        // Lấy vé của tài khoản đang đăng nhập.
        public async Task<List<TicketResponseDto>> GetMyTicketsAsync(
            int userId
        )
        {
            return await BuildTicketQuery()
                .Where(ticket =>
                    _context.Bookings.Any(booking =>
                        booking.BookingId == ticket.BookingId &&
                        booking.UserId == userId
                    )
                )
                .OrderByDescending(ticket => ticket.IssuedAt)
                .ThenByDescending(ticket => ticket.TicketId)
                .ToListAsync();
        }

        // Lấy chi tiết vé.
        public async Task<TicketResponseDto?> GetTicketByIdAsync(
            int ticketId
        )
        {
            return await BuildTicketQuery()
                .FirstOrDefaultAsync(ticket =>
                    ticket.TicketId == ticketId
                );
        }

        // Cập nhật trạng thái vé.
        public async Task<TicketResponseDto?> UpdateTicketStatusAsync(
            int ticketId,
            string ticketStatus
        )
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(item =>
                    item.TicketId == ticketId
                );

            if (ticket == null)
            {
                return null;
            }

            if (ticketStatus != "Used")
            {
                throw new InvalidOperationException(
                    "API hiện chỉ hỗ trợ chuyển vé sang trạng thái Used."
                );
            }

            if (ticket.TicketStatus == "Used")
            {
                throw new InvalidOperationException(
                    "Vé này đã được sử dụng."
                );
            }

            if (ticket.TicketStatus == "Cancelled")
            {
                throw new InvalidOperationException(
                    "Không thể sử dụng vé đã bị hủy."
                );
            }

            if (ticket.TicketStatus != "Valid")
            {
                throw new InvalidOperationException(
                    "Trạng thái vé hiện tại không hợp lệ."
                );
            }

            var booking = await (
                from bookingSeat in _context.BookingSeats
                join item in _context.Bookings
                    on bookingSeat.BookingId equals item.BookingId
                where bookingSeat.BookingSeatId == ticket.BookingSeatId
                select item
            ).FirstOrDefaultAsync();

            if (booking == null)
            {
                throw new InvalidOperationException(
                    "Không tìm thấy đơn đặt vé liên quan."
                );
            }

            if (booking.BookingStatus != "Confirmed")
            {
                throw new InvalidOperationException(
                    "Đơn đặt vé chưa được xác nhận."
                );
            }

            if (
                booking.PaymentStatus != "Paid" &&
                booking.PaymentStatus != "Success"
            )
            {
                throw new InvalidOperationException(
                    "Đơn đặt vé chưa thanh toán thành công."
                );
            }

            ticket.TicketStatus = "Used";
            ticket.CheckedInAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetTicketByIdAsync(ticketId);
        }

        // Thống kê vé.
        public async Task<TicketStatisticsDto> GetTicketStatisticsAsync()
        {
            return await _context.Tickets
                .AsNoTracking()
                .GroupBy(ticket => 1)
                .Select(group => new TicketStatisticsDto
                {
                    Total = group.Count(),

                    Valid = group.Count(ticket =>
                        ticket.TicketStatus == "Valid"
                    ),

                    Used = group.Count(ticket =>
                        ticket.TicketStatus == "Used"
                    ),

                    Cancelled = group.Count(ticket =>
                        ticket.TicketStatus == "Cancelled"
                    )
                })
                .FirstOrDefaultAsync()
                ?? new TicketStatisticsDto();
        }

        // Truy vấn vé và các bảng liên quan.
        private IQueryable<TicketResponseDto> BuildTicketQuery()
        {
            return
                from ticket in _context.Tickets.AsNoTracking()

                join bookingSeat in _context.BookingSeats.AsNoTracking()
                    on ticket.BookingSeatId equals bookingSeat.BookingSeatId

                join booking in _context.Bookings.AsNoTracking()
                    on bookingSeat.BookingId equals booking.BookingId

                join showtimeSeat in _context.ShowtimeSeats.AsNoTracking()
                    on bookingSeat.ShowtimeSeatId
                    equals showtimeSeat.ShowtimeSeatId

                join seat in _context.Seats.AsNoTracking()
                    on showtimeSeat.SeatId equals seat.SeatId

                join seatType in _context.SeatTypes.AsNoTracking()
                    on seat.SeatTypeId equals seatType.SeatTypeId

                join showtime in _context.Showtimes.AsNoTracking()
                    on showtimeSeat.ShowtimeId equals showtime.ShowtimeId

                join movieVersion in _context.MovieVersions.AsNoTracking()
                    on showtime.MovieVersionId
                    equals movieVersion.MovieVersionId

                join movie in _context.Movies.AsNoTracking()
                    on movieVersion.MovieId equals movie.MovieId

                join room in _context.CinemaRooms.AsNoTracking()
                    on showtime.RoomId equals room.RoomId

                join cinema in _context.Cinemas.AsNoTracking()
                    on room.CinemaId equals cinema.CinemaId

                select new TicketResponseDto
                {
                    TicketId = ticket.TicketId,
                    BookingSeatId = ticket.BookingSeatId,
                    TicketCode = ticket.TicketCode,
                    QRCode = ticket.QRCode,
                    IssuedAt = ticket.IssuedAt,
                    TicketStatus = ticket.TicketStatus,
                    CheckedInAt = ticket.CheckedInAt,

                    BookingId = booking.BookingId,
                    BookingCode = booking.BookingCode,

                    ShowtimeId = showtime.ShowtimeId,

                    PaymentMethod = _context.Payments
                        .AsNoTracking()
                        .Where(payment =>
                            payment.BookingId == booking.BookingId
                        )
                        .OrderByDescending(payment => payment.CreatedAt)
                        .Select(payment => payment.PaymentMethod)
                        .FirstOrDefault(),

                    PaymentStatus = booking.PaymentStatus,

                    TicketPrice = bookingSeat.TicketPrice,

                    Movie = new TicketMovieDto
                    {
                        MovieId = movie.MovieId,
                        Title = movie.Title
                    },

                    Cinema = new TicketCinemaDto
                    {
                        CinemaId = cinema.CinemaId,
                        Name = cinema.CinemaName
                    },

                    Room = new TicketRoomDto
                    {
                        RoomName = room.RoomName
                    },

                    Showtime = new TicketShowtimeDto
                    {
                        StartTime = showtime.StartTime,
                        EndTime = showtime.EndTime,
                        MovieVersion = movieVersion.VersionName
                    },

                    Seat = new TicketSeatDto
                    {
                        SeatId = seat.SeatId,
                        SeatCode = seat.SeatRow +
                            seat.SeatNumber.ToString(),
                        SeatTypeName = seatType.SeatTypeName
                    }
                };
        }

        // Chuẩn hóa trạng thái.
        private static string NormalizeStatus(string status)
        {
            return status.Trim().ToLowerInvariant() switch
            {
                "valid" => "Valid",
                "unused" => "Valid",
                "used" => "Used",
                "cancelled" => "Cancelled",
                "canceled" => "Cancelled",
                _ => status.Trim()
            };
        }
    }
}