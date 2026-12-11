namespace ViewBookCinemas.API.Models.DTOs.Ticket
{
    public class TicketStatisticsDto
    {
        public int Total { get; set; }
        public int Valid { get; set; }
        public int Used { get; set; }
        public int Cancelled { get; set; }
    }
}