
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Actor;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActorController : ControllerBase
    {
        private readonly IActorService _actorService;

        public ActorController(IActorService actorService)
        {
            _actorService = actorService;
        }

        // GET: api/actors
        // GET: api/actors?keyword=...
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<ActorResponseDto>>> GetAllActors(
            [FromQuery] string? keyword
        )
        {
            var actors = await _actorService.GetAllActorsAsync(keyword);

            return Ok(actors);
        }

        // GET: api/actors/1
        [HttpGet("{actorId:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ActorResponseDto>> GetActorById(
            int actorId
        )
        {
            var actor = await _actorService.GetActorByIdAsync(actorId);

            if (actor == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy diễn viên."
                });
            }

            return Ok(actor);
        }

        // GET: api/actors/1/movies
        [HttpGet("{actorId:int}/movies")]
        [AllowAnonymous]
        public async Task<ActionResult<List<ActorMovieResponseDto>>> GetMoviesByActor(
            int actorId
        )
        {
            var actor = await _actorService.GetActorByIdAsync(actorId);

            if (actor == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy diễn viên."
                });
            }

            var movies = await _actorService.GetMoviesByActorAsync(actorId);

            return Ok(movies);
        }

        // POST: api/actors
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ActorResponseDto>> CreateActor(
            [FromBody] ActorRequestDto request
        )
        {
            var validationResult = ValidateActorRequest(request);

            if (validationResult != null)
            {
                return validationResult;
            }

            var actor = await _actorService.CreateActorAsync(request);

            return CreatedAtAction(
                nameof(GetActorById),
                new { actorId = actor.ActorId },
                actor
            );
        }

        // PUT: api/actors/1
        [HttpPut("{actorId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ActorResponseDto>> UpdateActor(
            int actorId,
            [FromBody] ActorRequestDto request
        )
        {
            var validationResult = ValidateActorRequest(request);

            if (validationResult != null)
            {
                return validationResult;
            }

            var actor = await _actorService.UpdateActorAsync(
                actorId,
                request
            );

            if (actor == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy diễn viên."
                });
            }

            return Ok(actor);
        }

        // DELETE: api/actors/1
        [HttpDelete("{actorId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteActor(int actorId)
        {
            var actor = await _actorService.GetActorByIdAsync(actorId);

            if (actor == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy diễn viên."
                });
            }

            var isInUse = await _actorService.IsActorInUseAsync(actorId);

            if (isInUse)
            {
                return Conflict(new
                {
                    message = "Không thể xóa diễn viên đang được liên kết với phim."
                });
            }

            await _actorService.DeleteActorAsync(actorId);

            return Ok(new
            {
                message = "Xóa diễn viên thành công."
            });
        }

        // Validate dữ liệu diễn viên
        private ActionResult? ValidateActorRequest(ActorRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return BadRequest(new
                {
                    message = "Tên diễn viên không được để trống."
                });
            }

            if (request.DateOfBirth.HasValue &&
                request.DateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest(new
                {
                    message = "Ngày sinh không được lớn hơn ngày hiện tại."
                });
            }

            if (request.Status != "Active" &&
                request.Status != "Inactive")
            {
                return BadRequest(new
                {
                    message = "Trạng thái chỉ được là Active hoặc Inactive."
                });
            }

            return null;
        }
    }
}
