using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Ticket;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    [Authorize(Roles = "Admin,Manager")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        // GET: api/tickets
        // GET: api/tickets?keyword=VBC
        // GET: api/tickets?ticketStatus=Valid
        // GET: api/tickets?ticketStatus=Used
        // GET: api/tickets?cinemaId=1
        // GET: api/tickets?fromDate=2026-11-01&toDate=2026-11-30
        [HttpGet]
        public async Task<ActionResult<List<TicketResponseDto>>> GetAllTickets(
            [FromQuery] string? keyword,
            [FromQuery] string? ticketStatus,
            [FromQuery] int? cinemaId,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate
        )
        {
            if (cinemaId.HasValue && cinemaId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "CinemaId không hợp lệ."
                });
            }

            if (
                fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date
            )
            {
                return BadRequest(new
                {
                    message = "Ngày bắt đầu không được sau ngày kết thúc."
                });
            }

            if (!string.IsNullOrWhiteSpace(ticketStatus))
            {
                var validStatuses = new[]
                {
                    "Valid",
                    "Unused",
                    "Used",
                    "Cancelled",
                    "Canceled"
                };

                if (!validStatuses.Contains(
                    ticketStatus.Trim(),
                    StringComparer.OrdinalIgnoreCase
                ))
                {
                    return BadRequest(new
                    {
                        message = "Trạng thái vé không hợp lệ."
                    });
                }
            }

            var tickets = await _ticketService.GetAllTicketsAsync(
                keyword,
                ticketStatus,
                cinemaId,
                fromDate,
                toDate
            );

            return Ok(tickets);
        }

        // GET: api/tickets/statistics
        [HttpGet("statistics")]
        public async Task<ActionResult<TicketStatisticsDto>>
            GetTicketStatistics()
        {
            var statistics =
                await _ticketService.GetTicketStatisticsAsync();

            return Ok(statistics);
        }

        // GET: api/tickets/1
        [HttpGet("{ticketId:int}")]
        public async Task<ActionResult<TicketResponseDto>> GetTicketById(
            int ticketId
        )
        {
            if (ticketId <= 0)
            {
                return BadRequest(new
                {
                    message = "TicketId không hợp lệ."
                });
            }

            var ticket = await _ticketService.GetTicketByIdAsync(
                ticketId
            );

            if (ticket == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy vé xem phim."
                });
            }

            return Ok(ticket);
        }

        // PATCH: api/tickets/1/status
        [HttpPatch("{ticketId:int}/status")]
        public async Task<ActionResult<TicketResponseDto>>
            UpdateTicketStatus(
                int ticketId,
                [FromBody] UpdateTicketStatusRequest request
            )
        {
            if (ticketId <= 0)
            {
                return BadRequest(new
                {
                    message = "TicketId không hợp lệ."
                });
            }

            if (
                !string.Equals(
                    request.TicketStatus?.Trim(),
                    "Used",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return BadRequest(new
                {
                    message = "API hiện chỉ hỗ trợ chuyển vé sang trạng thái Used."
                });
            }

            try
            {
                var ticket =
                    await _ticketService.UpdateTicketStatusAsync(
                        ticketId,
                        "Used"
                    );

                if (ticket == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy vé xem phim."
                    });
                }

                return Ok(ticket);
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
        }
    }
}
