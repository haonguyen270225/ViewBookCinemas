
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.DTOs.Seat;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/seat-types")]
    public class SeatTypesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SeatTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/seat-types
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<SeatTypeResponseDto>>> GetSeatTypes(
            CancellationToken cancellationToken)
        {
            var seatTypes = await _context.SeatTypes
                .AsNoTracking()
                .Where(item => item.Status)
                .OrderBy(item => item.SeatTypeId)
                .Select(item => new SeatTypeResponseDto
                {
                    SeatTypeId = item.SeatTypeId,
                    SeatTypeName = item.SeatTypeName,
                    Description = item.Description,
                    AdditionalPrice = item.AdditionalPrice,
                    Status = item.Status
                })
                .ToListAsync(cancellationToken);

            return Ok(seatTypes);
        }
    }
}
