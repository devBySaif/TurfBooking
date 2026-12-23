using System.ComponentModel.DataAnnotations;

namespace TurfBooking.BLL.DTOs;

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record OwnerCreateDto(
    [Required] string FullName,
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password,
    [Required] string Phone,
    string BusinessName);

public record OwnerDto(
    Guid UserId,
    string FullName,
    string Email,
    string Phone,
    string BusinessName,
    string ContactNumber);

public record TurfUpdateDto(
    [Required] string Location,
    string? Description,
    [Range(0.01, 999999)] decimal PricePerHour,
    [Range(1, 10000)] int Capacity,
    bool IsAvailable);

public record TurfDto(
    int TurfId,
    string Name,
    string Location,
    string? Description,
    decimal PricePerHour,
    int Capacity,
    bool IsAvailable);

public record SlotCreateDto([Required] string Day, TimeOnly StartTime, TimeOnly EndTime);
public record SlotUpdateDto([Required] string Day, TimeOnly StartTime, TimeOnly EndTime);
public record SlotStatusDto(bool IsActive);
public record SlotDto(int SlotId, string Day, TimeOnly StartTime, TimeOnly EndTime, bool IsActive);

public record BookingDto(
    int BookingId,
    DateOnly BookingDate,
    string Status,
    decimal TotalAmount,
    int SlotId,
    TimeOnly StartTime,
    TimeOnly EndTime,
    Guid CustomerId,
    string CustomerName,
    string CustomerEmail,
    string CustomerPhone);

public record PaymentDto(
    int PaymentId,
    int BookingId,
    decimal Amount,
    string PaymentMethod,
    string PaymentStatus,
    DateTime? PaymentDate,
    string CustomerName);

public record PaymentConfirmDto([Required] string PaymentMethod = "Cash");
