
namespace ViewBookCinemas.API.Models.DTOs.Actor
{
    public class ActorResponseDto
    {
        public int ActorId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? Biography { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public string? Gender { get; set; }

        public string? Nationality { get; set; }

        public string? AvatarUrl { get; set; }

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
