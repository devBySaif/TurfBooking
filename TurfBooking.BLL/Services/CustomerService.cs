using Microsoft.AspNetCore.Identity;
using TurfBooking.BLL.DTOs;
using TurfBooking.BLL.Interfaces;
using TurfBooking.DAL.Models;
using TurfBooking.DAL.Repositories;

namespace TurfBooking.BLL.Services;

public class ConflictException(string message) : Exception(message);

public class CustomerService(
    IUserRepository users,
    ICustomerProfileRepository customerProfiles,
    ITurfRepository turfs,
    ITimeSlotRepository slots,
    ICustomerBookingRepository bookings,
    ICustomerPaymentRepository payments,
    IPasswordHasher<User> hasher) : ICustomerService
{
    private static string NormalizeDay(string day)
    {
        if (!Enum.TryParse<DayOfWeek>(day.Trim(), true, out var parsed))
        {
            throw new InvalidOperationException(
                "Invalid day. Use Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, or Saturday.");
        }

        return parsed.ToString();
    }

    private static CustomerResponseDTO MapRegisterResponse(User user, CustomerProfile profile) =>
        new(
            user.UserId,
            user.FullName,
            user.Email,
            user.Phone,
            user.Role,
            profile.Address,
            profile.PreferredPosition,
            user.CreatedAt);

    private static CustomerProfileDTO MapProfile(User user, CustomerProfile profile) =>
        new(
            user.UserId,
            user.FullName,
            user.Email,
            user.Phone,
            user.Role,
            profile.Address,
            profile.PreferredPosition,
            user.CreatedAt);

    private static CustomerTurfResponseDTO MapTurf(Turf turf) =>
        new(
            turf.TurfId,
            turf.Name,
            turf.Location,
            turf.Description,
            turf.PricePerHour,
            turf.Capacity,
            turf.IsAvailable);

    private static CustomerBookingResponseDTO MapBookingSummary(Booking booking) =>
        new(
            booking.BookingId,
            booking.Turf.Name,
            booking.BookingDate,
            booking.Slot.StartTime,
            booking.Slot.EndTime,
            booking.TotalAmount,
            booking.Status,
            booking.Payment?.PaymentStatus ?? "Pending");

    private static CustomerBookingDetailsDTO MapBookingDetails(Booking booking) =>
        new(
            booking.BookingId,
            booking.TurfId,
            booking.Turf.Name,
            booking.Turf.Location,
            booking.SlotId,
            booking.Slot.Day,
            booking.Slot.StartTime,
            booking.Slot.EndTime,
            booking.BookingDate,
            booking.TotalAmount,
            booking.Status,
            booking.CreatedAt,
            booking.Payment?.PaymentId,
            booking.Payment?.PaymentMethod,
            booking.Payment?.PaymentStatus,
            booking.Payment?.PaymentDate);

    private static CustomerPaymentResponseDTO MapPayment(Payment payment) =>
        new(
            payment.PaymentId,
            payment.BookingId,
            payment.Amount,
            payment.PaymentMethod,
            payment.PaymentStatus,
            payment.PaymentDate);

    public async Task<CustomerResponseDTO> RegisterAsync(CustomerRegisterDTO dto)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        if (await users.GetByEmailAsync(normalizedEmail) is not null)
        {
            throw new ConflictException("An account with this email already exists.");
        }

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = normalizedEmail,
            Phone = dto.Phone.Trim(),
            Role = Roles.Customer,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = hasher.HashPassword(user, dto.Password);

        var profile = new CustomerProfile
        {
            UserId = user.UserId,
            Address = dto.Address?.Trim() ?? string.Empty,
            PreferredPosition = string.IsNullOrWhiteSpace(dto.PreferredPosition)
                ? null
                : dto.PreferredPosition.Trim()
        };

        await users.AddAsync(user);
        await customerProfiles.AddAsync(profile);

        return MapRegisterResponse(user, profile);
    }

    public async Task<CustomerProfileDTO?> GetProfileAsync(Guid userId)
    {
        var profile = await customerProfiles.GetByUserIdAsync(userId);
        return profile is null || profile.User.Role != Roles.Customer
            ? null
            : MapProfile(profile.User, profile);
    }

    public async Task<CustomerProfileDTO?> UpdateProfileAsync(Guid userId, CustomerProfileUpdateDTO dto)
    {
        var profile = await customerProfiles.GetByUserIdAsync(userId);
        if (profile is null || profile.User.Role != Roles.Customer)
        {
            return null;
        }

        profile.User.FullName = dto.FullName.Trim();
        profile.User.Phone = dto.Phone.Trim();
        profile.Address = dto.Address?.Trim() ?? string.Empty;
        profile.PreferredPosition = string.IsNullOrWhiteSpace(dto.PreferredPosition)
            ? null
            : dto.PreferredPosition.Trim();

        await users.UpdateAsync(profile.User);
        await customerProfiles.UpdateAsync(profile);

        return MapProfile(profile.User, profile);
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordDTO dto)
    {
        var user = await users.GetAsync(userId);
        if (user is null || !user.IsActive || user.Role != Roles.Customer)
        {
            return false;
        }

        var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, dto.CurrentPassword);
        if (verify == PasswordVerificationResult.Failed)
        {
            throw new InvalidOperationException("Current password is incorrect.");
        }

        user.PasswordHash = hasher.HashPassword(user, dto.NewPassword);
        await users.UpdateAsync(user);
        return true;
    }

    public async Task<CustomerTurfResponseDTO> GetTurfAsync()
    {
        var turf = await turfs.GetAsync()
            ?? throw new InvalidOperationException("Turf not initialized.");

        return MapTurf(turf);
    }

    public async Task<List<AvailableSlotDTO>> GetActiveSlotsAsync(string? day = null)
    {
        var normalizedDay = string.IsNullOrWhiteSpace(day) ? null : NormalizeDay(day);
        var activeSlots = (await slots.GetAllAsync(normalizedDay))
            .Where(s => s.IsActive)
            .ToList();

        return activeSlots
            .Select(s => new AvailableSlotDTO(s.SlotId, s.Day, s.StartTime, s.EndTime, true))
            .ToList();
    }

    public async Task<List<AvailableSlotDTO>> GetAvailabilityAsync(DateOnly date)
    {
        if (date < DateOnly.FromDateTime(DateTime.Today))
        {
            throw new InvalidOperationException("Cannot check availability for a past date.");
        }

        var turf = await turfs.GetAsync()
            ?? throw new InvalidOperationException("Turf not initialized.");

        var dayName = date.DayOfWeek.ToString();
        var activeSlots = (await slots.GetAllAsync(dayName))
            .Where(s => s.IsActive)
            .ToList();

        var bookedSlotIds = await bookings.GetBookedSlotIdsByDateAsync(date);

        return activeSlots
            .Select(s => new AvailableSlotDTO(
                s.SlotId,
                s.Day,
                s.StartTime,
                s.EndTime,
                turf.IsAvailable && !bookedSlotIds.Contains(s.SlotId)))
            .ToList();
    }

    public async Task<CustomerBookingDetailsDTO> CreateBookingAsync(Guid customerId, CreateBookingDTO dto)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (dto.BookingDate < today)
        {
            throw new InvalidOperationException("Booking date cannot be in the past.");
        }

        var turf = await turfs.GetAsync()
            ?? throw new InvalidOperationException("Turf not initialized.");

        if (!turf.IsAvailable)
        {
            throw new InvalidOperationException("Pacific Ground is currently unavailable for booking.");
        }

        var slot = await slots.GetAsync(dto.SlotId);
        if (slot is null || slot.TurfId != turf.TurfId)
        {
            throw new InvalidOperationException("Selected time slot does not exist.");
        }

        if (!slot.IsActive)
        {
            throw new InvalidOperationException("Selected time slot is inactive.");
        }

        var expectedDay = dto.BookingDate.DayOfWeek.ToString();
        if (!string.Equals(slot.Day, expectedDay, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Selected slot is for {slot.Day}, which does not match {dto.BookingDate:yyyy-MM-dd} ({expectedDay}).");
        }

        var booking = new Booking
        {
            CustomerId = customerId,
            TurfId = turf.TurfId,
            SlotId = slot.SlotId,
            BookingDate = dto.BookingDate,
            TotalAmount = turf.PricePerHour,
            Status = BookingStatuses.Pending,
            CreatedAt = DateTime.UtcNow
        };

        var payment = new Payment
        {
            Amount = turf.PricePerHour,
            PaymentMethod = "Cash",
            PaymentStatus = "Pending",
            PaymentDate = null
        };

        var created = await bookings.CreateBookingWithPaymentAsync(booking, payment);
        if (created is null)
        {
            throw new ConflictException("This time slot is already booked for the selected date.");
        }

        return MapBookingDetails(created);
    }

    public async Task<List<CustomerBookingResponseDTO>> GetBookingsAsync(Guid customerId) =>
        (await bookings.GetByCustomerAsync(customerId))
            .Select(MapBookingSummary)
            .ToList();

    public async Task<List<CustomerBookingResponseDTO>> GetBookingHistoryAsync(Guid customerId) =>
        (await bookings.GetHistoryByCustomerAsync(customerId))
            .Select(MapBookingSummary)
            .ToList();

    public async Task<CustomerBookingDetailsDTO?> GetBookingDetailsAsync(Guid customerId, int bookingId)
    {
        var booking = await bookings.GetByIdForCustomerAsync(bookingId, customerId);
        return booking is null ? null : MapBookingDetails(booking);
    }

    public async Task<CustomerBookingResponseDTO?> CancelBookingAsync(Guid customerId, int bookingId)
    {
        var booking = await bookings.GetByIdForCustomerAsync(bookingId, customerId);
        if (booking is null)
        {
            return null;
        }

        if (booking.Status != BookingStatuses.Pending)
        {
            throw new InvalidOperationException("Only pending bookings can be cancelled.");
        }

        booking.Status = BookingStatuses.Cancelled;
        await bookings.UpdateAsync(booking);

        return MapBookingSummary(booking);
    }

    public async Task<List<CustomerPaymentResponseDTO>> GetPaymentsAsync(Guid customerId) =>
        (await payments.GetByCustomerAsync(customerId))
            .Select(MapPayment)
            .ToList();

    public async Task<CustomerPaymentResponseDTO?> GetPaymentDetailsAsync(Guid customerId, int paymentId)
    {
        var payment = await payments.GetByIdForCustomerAsync(paymentId, customerId);
        return payment is null ? null : MapPayment(payment);
    }
}
