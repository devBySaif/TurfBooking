using System.ComponentModel.DataAnnotations;

namespace TurfBooking.BLL.DTOs;

public record AuthenticatedUserDto(
    Guid UserId,
    string FullName,
    string Email,
    string Phone,
    string Role);

public record CustomerRegisterDTO(
    [Required, MaxLength(150)] string FullName,
    [Required, EmailAddress, MaxLength(200)] string Email,
    [Required, MinLength(8), MaxLength(100)] string Password,
    [Required, MaxLength(30)] string Phone,
    [MaxLength(300)] string? Address,
    [MaxLength(50)] string? PreferredPosition);

public record CustomerResponseDTO(
    Guid UserId,
    string FullName,
    string Email,
    string Phone,
    string Role,
    string Address,
    string? PreferredPosition,
    DateTime CreatedAt);

public record CustomerProfileDTO(
    Guid UserId,
    string FullName,
    string Email,
    string Phone,
    string Role,
    string Address,
    string? PreferredPosition,
    DateTime CreatedAt);

public record CustomerProfileUpdateDTO(
    [Required, MaxLength(150)] string FullName,
    [Required, MaxLength(30)] string Phone,
    [MaxLength(300)] string? Address,
    [MaxLength(50)] string? PreferredPosition);

public record ChangePasswordDTO(
    [Required] string CurrentPassword,
    [Required, MinLength(8), MaxLength(100)] string NewPassword);

public record CustomerTurfResponseDTO(
    int TurfId,
    string Name,
    string Location,
    string? Description,
    decimal PricePerHour,
    int Capacity,
    bool IsAvailable);

public record AvailableSlotDTO(
    int SlotId,
    string Day,
    TimeOnly StartTime,
    TimeOnly EndTime,
    bool IsAvailable);

public record CreateBookingDTO(
    [Range(1, int.MaxValue)] int SlotId,
    [Required] DateOnly BookingDate);

public record CustomerBookingResponseDTO(
    int BookingId,
    string TurfName,
    DateOnly BookingDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    decimal TotalAmount,
    string BookingStatus,
    string PaymentStatus);

public record CustomerBookingDetailsDTO(
    int BookingId,
    int TurfId,
    string TurfName,
    string TurfLocation,
    int SlotId,
    string Day,
    TimeOnly StartTime,
    TimeOnly EndTime,
    DateOnly BookingDate,
    decimal TotalAmount,
    string BookingStatus,
    DateTime CreatedAt,
    int? PaymentId,
    string? PaymentMethod,
    string? PaymentStatus,
    DateTime? PaymentDate);

public record CustomerPaymentResponseDTO(
    int PaymentId,
    int BookingId,
    decimal Amount,
    string PaymentMethod,
    string PaymentStatus,
    DateTime? PaymentDate);
