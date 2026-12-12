using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Ticket;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    [Authorize(Roles = "Customer")]
    public class CustomerTicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public CustomerTicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        // GET: api/tickets/my
        [HttpGet("my")]
        public async Task<ActionResult<List<TicketResponseDto>>> GetMyTickets()
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (
                !int.TryParse(userIdValue, out int userId) ||
                userId <= 0
            )
            {
                return Unauthorized(new
                {
                    message = "Không xác định được tài khoản đăng nhập."
                });
            }

            var tickets = await _ticketService.GetMyTicketsAsync(userId);

            return Ok(tickets);
        }
    }
}