namespace ViewBookCinemas.API.Models.DTOs.Promotion
{
    public class PromotionStatisticsDto
    {
        public int TotalPromotions { get; set; }

        public int ActivePromotions { get; set; }

        public int InactivePromotions { get; set; }

        public int TotalUsed { get; set; }
    }
}