using TurfBooking.BLL.DTOs;

namespace TurfBooking.BLL.Interfaces;

public interface IAuthService
{
    Task<OwnerDto?> LoginAsync(LoginDto dto);
    Task<OwnerDto?> CurrentAsync(Guid id);
    Task<OwnerDto> CreateOwnerAsync(OwnerCreateDto dto);
    Task<AuthenticatedUserDto?> LoginUserAsync(LoginDto dto);
    Task<AuthenticatedUserDto?> CurrentUserAsync(Guid id);
}

public interface IOwnerService
{
    Task<TurfDto> TurfAsync();
    Task<TurfDto> UpdateTurfAsync(TurfUpdateDto dto);
    Task<List<SlotDto>> SlotsAsync(string? day = null);
    Task<List<SlotDto>> AvailableSlotsAsync(DateOnly date);
    Task<SlotDto?> SlotAsync(int id);
    Task<SlotDto> AddSlotAsync(SlotCreateDto dto);
    Task<SlotDto?> UpdateSlotAsync(int id, SlotUpdateDto dto);
    Task<SlotDto?> SetSlotStatusAsync(int id, bool active);
    Task<List<BookingDto>> BookingsAsync();
    Task<BookingDto?> BookingAsync(int id);
    Task<BookingDto?> SetBookingAsync(int id, string status);
    Task<List<PaymentDto>> PaymentsAsync();
    Task<PaymentDto?> PaymentAsync(int id);
    Task<PaymentDto?> ConfirmPaymentAsync(int id, string method);
}
