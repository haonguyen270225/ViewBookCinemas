namespace ViewBookCinemas.API.Models.DTOs.Customer
{
    public class CustomerStatisticsDto
    {
        public int Total { get; set; }

        public int Active { get; set; }

        public int Inactive { get; set; }

        public int NewToday { get; set; }
    }
}