
namespace ViewBookCinemas.API.Models.DTOs.Cinema
{
    public class CinemaResponseDto
    {
        public int CinemaId { get; set; }

        public string CinemaName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Province { get; set; } = string.Empty;

        public string? District { get; set; }

        public string? Ward { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public string? OpeningTime { get; set; }

        public string? ClosingTime { get; set; }

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
