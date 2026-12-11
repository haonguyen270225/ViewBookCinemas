namespace ViewBookCinemas.API.Models.DTOs.Customer
{
    public class ResetCustomerPasswordResponseDto
    {
        public CustomerResponseDto Customer { get; set; } = null!;

        public string TemporaryPassword { get; set; } = string.Empty;
    }
}