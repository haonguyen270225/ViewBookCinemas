using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.Ticket
{
    public class UpdateTicketStatusRequest
    {
        [Required]
        [StringLength(20)]
        public string TicketStatus { get; set; } = string.Empty;
    }
}