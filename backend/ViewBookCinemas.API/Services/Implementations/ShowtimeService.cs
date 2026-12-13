
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Showtime;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Services.Implementations
{
    public class ShowtimeService : IShowtimeService
    {
        private readonly ApplicationDbContext _context;

        public ShowtimeService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all showtimes with filters
        public async Task<List<ShowtimeResponseDto>> GetAllShowtimesAsync(
            int? movieId = null,
            int? cinemaId = null,
            int? roomId = null,
            DateTime? date = null,
            string? status = null
        )
        {
            var query =
                from showtime in _context.Showtimes.AsNoTracking()
                join movieVersion in _context.MovieVersions.AsNoTracking()
                    on showtime.MovieVersionId equals movieVersion.MovieVersionId
                join movie in _context.Movies.AsNoTracking()
                    on movieVersion.MovieId equals movie.MovieId
                join room in _context.CinemaRooms.AsNoTracking()
                    on showtime.RoomId equals room.RoomId
                join cinema in _context.Cinemas.AsNoTracking()
                    on room.CinemaId equals cinema.CinemaId
                select new
                {
                    Showtime = showtime,
                    MovieVersion = movieVersion,
                    Movie = movie,
                    Room = room,
                    Cinema = cinema
                };

            if (movieId.HasValue)
            {
                query = query.Where(item =>
                    item.Movie.MovieId == movieId.Value
                );
            }

            if (cinemaId.HasValue)
            {
                query = query.Where(item =>
                    item.Cinema.CinemaId == cinemaId.Value
                );
            }

            if (roomId.HasValue)
            {
                query = query.Where(item =>
                    item.Room.RoomId == roomId.Value
                );
            }

            if (date.HasValue)
            {
                var startOfDay = date.Value.Date;
                var endOfDay = startOfDay.AddDays(1);

                query = query.Where(item =>
                    item.Showtime.StartTime >= startOfDay &&
                    item.Showtime.StartTime < endOfDay
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var normalizedStatus = status.Trim();

                query = query.Where(item =>
                    item.Showtime.Status == normalizedStatus
                );
            }

            var results = await query
                .OrderBy(item => item.Showtime.StartTime)
                .ThenBy(item => item.Cinema.CinemaId)
                .ThenBy(item => item.Room.RoomId)
                .ToListAsync();

            return results.Select(item => MapToResponse(
                item.Showtime,
                item.MovieVersion,
                item.Movie,
                item.Room,
                item.Cinema
            )).ToList();
        }

        // Get showtime by ID
        public async Task<ShowtimeResponseDto?> GetShowtimeByIdAsync(
            int showtimeId
        )
        {
            var result = await (
                from showtime in _context.Showtimes.AsNoTracking()
                join movieVersion in _context.MovieVersions.AsNoTracking()
                    on showtime.MovieVersionId equals movieVersion.MovieVersionId
                join movie in _context.Movies.AsNoTracking()
                    on movieVersion.MovieId equals movie.MovieId
                join room in _context.CinemaRooms.AsNoTracking()
                    on showtime.RoomId equals room.RoomId
                join cinema in _context.Cinemas.AsNoTracking()
                    on room.CinemaId equals cinema.CinemaId
                where showtime.ShowtimeId == showtimeId
                select new
                {
                    Showtime = showtime,
                    MovieVersion = movieVersion,
                    Movie = movie,
                    Room = room,
                    Cinema = cinema
                }
            ).FirstOrDefaultAsync();

            if (result == null)
            {
                return null;
            }

            return MapToResponse(
                result.Showtime,
                result.MovieVersion,
                result.Movie,
                result.Room,
                result.Cinema
            );
        }

        // Create showtime and initialize its seats
        public async Task<ShowtimeResponseDto> CreateShowtimeAsync(
            ShowtimeRequestDto request
        )
        {
            await ValidateShowtimeRequestAsync(request);

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var showtime = new Showtime
                {
                    MovieVersionId = request.MovieVersionId,
                    RoomId = request.RoomId,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    BasePrice = request.BasePrice,
                    Status = NormalizeStatus(request.Status),
                    CreatedAt = DateTime.Now
                };

                _context.Showtimes.Add(showtime);

                await _context.SaveChangesAsync();

                await InitializeMissingShowtimeSeatsAsync(
                    showtime.ShowtimeId,
                    showtime.RoomId
                );

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (await GetShowtimeByIdAsync(
                    showtime.ShowtimeId
                ))!;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Update showtime
        public async Task<ShowtimeResponseDto?> UpdateShowtimeAsync(
            int showtimeId,
            ShowtimeRequestDto request
        )
        {
            var showtime = await _context.Showtimes
                .FirstOrDefaultAsync(item =>
                    item.ShowtimeId == showtimeId
                );

            if (showtime == null)
            {
                return null;
            }

            await ValidateShowtimeRequestAsync(
                request,
                excludeShowtimeId: showtimeId
            );

            var hasExistingSeatRecords = await _context.ShowtimeSeats
                .AnyAsync(item => item.ShowtimeId == showtimeId);

            // Changing the room would invalidate existing seat references.
            if (showtime.RoomId != request.RoomId &&
                hasExistingSeatRecords)
            {
                throw new InvalidOperationException(
                    "Không thể đổi phòng chiếu vì suất chiếu đã có dữ liệu ghế. " +
                    "Hãy giữ nguyên phòng để bảo toàn thông tin ghế và vé đã đặt."
                );
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                showtime.MovieVersionId = request.MovieVersionId;
                showtime.RoomId = request.RoomId;
                showtime.StartTime = request.StartTime;
                showtime.EndTime = request.EndTime;
                showtime.BasePrice = request.BasePrice;
                showtime.Status = NormalizeStatus(request.Status);
                showtime.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                await InitializeMissingShowtimeSeatsAsync(
                    showtime.ShowtimeId,
                    showtime.RoomId
                );

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetShowtimeByIdAsync(showtimeId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Delete showtime
        public async Task<bool> DeleteShowtimeAsync(
            int showtimeId
        )
        {
            var showtime = await _context.Showtimes
                .FirstOrDefaultAsync(item =>
                    item.ShowtimeId == showtimeId
                );

            if (showtime == null)
            {
                return false;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Only block deletion when actual booking history exists.
                // Generated ShowtimeSeat records alone are not booked tickets.
                var hasBookingHistory = await (
                    from bookingSeat in _context.BookingSeats.AsNoTracking()
                    join showtimeSeat in _context.ShowtimeSeats.AsNoTracking()
                        on bookingSeat.ShowtimeSeatId equals showtimeSeat.ShowtimeSeatId
                    where showtimeSeat.ShowtimeId == showtimeId
                    select bookingSeat.BookingSeatId
                ).AnyAsync();

                if (hasBookingHistory)
                {
                    throw new InvalidOperationException(
                        "Không thể xóa lịch chiếu vì đã có lịch sử đặt vé. " +
                        "Để bảo toàn dữ liệu giao dịch, vui lòng chuyển trạng thái lịch chiếu thành Đã hủy."
                    );
                }

                // Remove generated seat records before deleting the showtime.
                var showtimeSeats = await _context.ShowtimeSeats
                    .Where(item => item.ShowtimeId == showtimeId)
                    .ToListAsync();

                if (showtimeSeats.Count > 0)
                {
                    _context.ShowtimeSeats.RemoveRange(showtimeSeats);
                }

                _context.Showtimes.Remove(showtime);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch (InvalidOperationException)
            {
                await transaction.RollbackAsync();
                throw;
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                throw new InvalidOperationException(
                    "Không thể xóa lịch chiếu vì dữ liệu đang được sử dụng hoặc có liên kết khóa ngoại."
                );
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Add only missing seat records; preserve all existing seat statuses.
        private async Task InitializeMissingShowtimeSeatsAsync(
            int showtimeId,
            int roomId
        )
        {
            var activeSeats = await _context.Seats
                .AsNoTracking()
                .Where(seat =>
                    seat.RoomId == roomId &&
                    seat.Status == "Active"
                )
                .Select(seat => seat.SeatId)
                .ToListAsync();

            if (activeSeats.Count == 0)
            {
                throw new InvalidOperationException(
                    "Phòng chiếu chưa có ghế hoạt động. " +
                    "Vui lòng kiểm tra sơ đồ ghế trước khi tạo lịch chiếu."
                );
            }

            var existingSeatIds = await _context.ShowtimeSeats
                .AsNoTracking()
                .Where(item => item.ShowtimeId == showtimeId)
                .Select(item => item.SeatId)
                .ToListAsync();

            var existingSeatIdSet = existingSeatIds.ToHashSet();

            var missingSeats = activeSeats
                .Where(seatId => !existingSeatIdSet.Contains(seatId))
                .Select(seatId => new ShowtimeSeat
                {
                    ShowtimeId = showtimeId,
                    SeatId = seatId,
                    SeatStatus = "Available",
                    CreatedAt = DateTime.Now
                })
                .ToList();

            if (missingSeats.Count > 0)
            {
                _context.ShowtimeSeats.AddRange(missingSeats);
            }
        }

        // Validate showtime request
        private async Task ValidateShowtimeRequestAsync(
            ShowtimeRequestDto request,
            int? excludeShowtimeId = null
        )
        {
            // Validate start and end time
            if (request.EndTime <= request.StartTime)
            {
                throw new InvalidOperationException(
                    "Thời gian kết thúc phải sau thời gian bắt đầu."
                );
            }

            // Validate price
            if (request.BasePrice <= 0)
            {
                throw new InvalidOperationException(
                    "Giá vé phải lớn hơn 0."
                );
            }

            // Validate status
            var normalizedStatus = NormalizeStatus(request.Status);

            if (normalizedStatus != "Scheduled" &&
                normalizedStatus != "Completed" &&
                normalizedStatus != "Cancelled")
            {
                throw new InvalidOperationException(
                    "Trạng thái lịch chiếu không hợp lệ."
                );
            }

            // Validate movie version
            var movieVersion = await _context.MovieVersions
                .AsNoTracking()
                .FirstOrDefaultAsync(item =>
                    item.MovieVersionId == request.MovieVersionId
                );

            if (movieVersion == null)
            {
                throw new InvalidOperationException(
                    "Phiên bản phim không tồn tại."
                );
            }

            if (!movieVersion.Status)
            {
                throw new InvalidOperationException(
                    "Phiên bản phim đang ngừng hoạt động."
                );
            }

            var movie = await _context.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(item =>
                    item.MovieId == movieVersion.MovieId
                );

            if (movie == null)
            {
                throw new InvalidOperationException(
                    "Phim không tồn tại."
                );
            }

            if (!string.Equals(
                movie.Status,
                "NowShowing",
                StringComparison.OrdinalIgnoreCase
            ) &&
                !string.Equals(
                    movie.Status,
                    "ComingSoon",
                    StringComparison.OrdinalIgnoreCase
                ))
            {
                throw new InvalidOperationException(
                    "Phim không ở trạng thái được phép xếp lịch chiếu."
                );
            }

            // Validate room and cinema
            var room = await _context.CinemaRooms
                .AsNoTracking()
                .FirstOrDefaultAsync(item =>
                    item.RoomId == request.RoomId
                );

            if (room == null)
            {
                throw new InvalidOperationException(
                    "Phòng chiếu không tồn tại."
                );
            }

            if (!string.Equals(
                room.Status,
                "Active",
                StringComparison.OrdinalIgnoreCase
            ))
            {
                throw new InvalidOperationException(
                    "Phòng chiếu đang ngừng hoạt động."
                );
            }

            var cinema = await _context.Cinemas
                .AsNoTracking()
                .FirstOrDefaultAsync(item =>
                    item.CinemaId == room.CinemaId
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
                    "Rạp chiếu đang ngừng hoạt động."
                );
            }

            // Validate movie release period
            if (movie.ReleaseDate.HasValue &&
                request.StartTime.Date <
                movie.ReleaseDate.Value.ToDateTime(TimeOnly.MinValue).Date)
            {
                throw new InvalidOperationException(
                    "Không thể xếp lịch chiếu trước ngày khởi chiếu của phim."
                );
            }

            if (movie.EndDate.HasValue &&
                request.StartTime.Date >
                movie.EndDate.Value.ToDateTime(TimeOnly.MinValue).Date)
            {
                throw new InvalidOperationException(
                    "Không thể xếp lịch chiếu sau ngày kết thúc phát hành của phim."
                );
            }

            // Validate overlapping showtimes in the same room.
            if (normalizedStatus == "Scheduled")
            {
                var hasOverlap = await _context.Showtimes
                    .AsNoTracking()
                    .AnyAsync(existing =>
                        existing.RoomId == request.RoomId &&
                        existing.Status == "Scheduled" &&
                        existing.ShowtimeId != excludeShowtimeId &&
                        existing.StartTime < request.EndTime &&
                        existing.EndTime > request.StartTime
                    );

                if (hasOverlap)
                {
                    throw new InvalidOperationException(
                        "Phòng chiếu đã có lịch chiếu trùng với khoảng thời gian này."
                    );
                }
            }
        }

        // Normalize status
        private static string NormalizeStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return "Scheduled";
            }

            return status.Trim().ToLowerInvariant() switch
            {
                "scheduled" => "Scheduled",
                "completed" => "Completed",
                "cancelled" => "Cancelled",
                _ => status.Trim()
            };
        }

        // Map Entity to Response DTO
        private static ShowtimeResponseDto MapToResponse(
            Showtime showtime,
            MovieVersion movieVersion,
            Movie movie,
            CinemaRoom room,
            Cinema cinema
        )
        {
            return new ShowtimeResponseDto
            {
                ShowtimeId = showtime.ShowtimeId,

                MovieVersionId = movieVersion.MovieVersionId,
                MovieId = movie.MovieId,
                MovieTitle = movie.Title,

                VersionName = movieVersion.VersionName,
                AudioLanguage = movieVersion.AudioLanguage,
                SubtitleLanguage = movieVersion.SubtitleLanguage,
                VersionType = movieVersion.VersionType,

                CinemaId = cinema.CinemaId,
                CinemaName = cinema.CinemaName,

                RoomId = room.RoomId,
                RoomName = room.RoomName,
                RoomType = room.RoomType,

                StartTime = showtime.StartTime,
                EndTime = showtime.EndTime,
                BasePrice = showtime.BasePrice,
                Status = showtime.Status,
                CreatedAt = showtime.CreatedAt,
                UpdatedAt = showtime.UpdatedAt
            };
        }
    }
}
