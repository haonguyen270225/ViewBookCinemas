using ViewBookCinemas.API.Models.DTOs.Customer;

namespace ViewBookCinemas.API.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<List<CustomerResponseDto>> GetAllCustomersAsync(
            string? keyword = null,
            string? status = null
        );

        Task<CustomerResponseDto?> GetCustomerByIdAsync(int userId);

        Task<CustomerStatisticsDto> GetCustomerStatisticsAsync();

        Task<CustomerResponseDto?> UpdateCustomerAsync(
            int userId,
            UpdateCustomerRequestDto request
        );

        Task<CustomerResponseDto?> UpdateCustomerStatusAsync(
            int userId,
            string status
        );

        Task<CustomerResponseDto?> UpdateCustomerUsernameAsync(
            int userId,
            string username
        );

        Task<ResetCustomerPasswordResponseDto?> ResetCustomerPasswordAsync(
            int userId
        );
    }
}