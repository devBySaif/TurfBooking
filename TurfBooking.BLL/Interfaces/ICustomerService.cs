using TurfBooking.BLL.DTOs;

namespace TurfBooking.BLL.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponseDTO> RegisterAsync(CustomerRegisterDTO dto);
    Task<CustomerProfileDTO?> GetProfileAsync(Guid userId);
    Task<CustomerProfileDTO?> UpdateProfileAsync(Guid userId, CustomerProfileUpdateDTO dto);
    Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordDTO dto);
    Task<CustomerTurfResponseDTO> GetTurfAsync();
    Task<List<AvailableSlotDTO>> GetActiveSlotsAsync(string? day = null);
    Task<List<AvailableSlotDTO>> GetAvailabilityAsync(DateOnly date);
    Task<CustomerBookingDetailsDTO> CreateBookingAsync(Guid customerId, CreateBookingDTO dto);
    Task<List<CustomerBookingResponseDTO>> GetBookingsAsync(Guid customerId);
    Task<List<CustomerBookingResponseDTO>> GetBookingHistoryAsync(Guid customerId);
    Task<CustomerBookingDetailsDTO?> GetBookingDetailsAsync(Guid customerId, int bookingId);
    Task<CustomerBookingResponseDTO?> CancelBookingAsync(Guid customerId, int bookingId);
    Task<List<CustomerPaymentResponseDTO>> GetPaymentsAsync(Guid customerId);
    Task<CustomerPaymentResponseDTO?> GetPaymentDetailsAsync(Guid customerId, int paymentId);
}
