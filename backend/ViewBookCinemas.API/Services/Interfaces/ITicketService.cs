using ViewBookCinemas.API.Models.DTOs.Ticket;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface ITicketService
    {
        Task<List<TicketResponseDto>> GetAllTicketsAsync(
            string? keyword = null,
            string? ticketStatus = null,
            int? cinemaId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null
        );

        Task<List<TicketResponseDto>> GetMyTicketsAsync(
            int userId
        );

        Task<TicketResponseDto?> GetTicketByIdAsync(
            int ticketId
        );

        Task<TicketResponseDto?> UpdateTicketStatusAsync(
            int ticketId,
            string ticketStatus
        );

        Task<TicketStatisticsDto> GetTicketStatisticsAsync();
    }
}