using System.Data;
using Microsoft.EntityFrameworkCore;
using TurfBooking.DAL.EF;
using TurfBooking.DAL.Models;

namespace TurfBooking.DAL.Repositories;

public interface ICustomerProfileRepository
{
    Task<CustomerProfile?> GetByUserIdAsync(Guid userId);
    Task AddAsync(CustomerProfile profile);
    Task UpdateAsync(CustomerProfile profile);
}

public interface ICustomerBookingRepository
{
    Task<List<Booking>> GetByCustomerAsync(Guid customerId);
    Task<List<Booking>> GetHistoryByCustomerAsync(Guid customerId);
    Task<Booking?> GetByIdForCustomerAsync(int bookingId, Guid customerId);
    Task<HashSet<int>> GetBookedSlotIdsByDateAsync(DateOnly date);
    Task<Booking?> CreateBookingWithPaymentAsync(Booking booking, Payment payment);
    Task UpdateAsync(Booking booking);
}

public interface ICustomerPaymentRepository
{
    Task<List<Payment>> GetByCustomerAsync(Guid customerId);
    Task<Payment?> GetByIdForCustomerAsync(int paymentId, Guid customerId);
}

public class CustomerProfileRepository(AppDbContext db) : ICustomerProfileRepository
{
    public Task<CustomerProfile?> GetByUserIdAsync(Guid userId) =>
        db.CustomerProfiles
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);

    public async Task AddAsync(CustomerProfile profile)
    {
        db.CustomerProfiles.Add(profile);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(CustomerProfile profile)
    {
        db.CustomerProfiles.Update(profile);
        await db.SaveChangesAsync();
    }
}

public class CustomerBookingRepository(AppDbContext db) : ICustomerBookingRepository
{
    private IQueryable<Booking> QueryWithDetails() =>
        db.Bookings
            .Include(b => b.Turf)
            .Include(b => b.Slot)
            .Include(b => b.Payment);

    public Task<List<Booking>> GetByCustomerAsync(Guid customerId) =>
        QueryWithDetails()
            .Where(b => b.CustomerId == customerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public Task<List<Booking>> GetHistoryByCustomerAsync(Guid customerId) =>
        QueryWithDetails()
            .Where(b => b.CustomerId == customerId)
            .OrderByDescending(b => b.BookingDate)
            .ThenByDescending(b => b.Slot.StartTime)
            .ToListAsync();

    public Task<Booking?> GetByIdForCustomerAsync(int bookingId, Guid customerId) =>
        QueryWithDetails()
            .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.CustomerId == customerId);

    public async Task<HashSet<int>> GetBookedSlotIdsByDateAsync(DateOnly date)
    {
        var ids = await db.Bookings
            .Where(b => b.BookingDate == date &&
                (b.Status == BookingStatuses.Pending || b.Status == BookingStatuses.Approved))
            .Select(b => b.SlotId)
            .ToListAsync();

        return ids.ToHashSet();
    }

    public async Task<Booking?> CreateBookingWithPaymentAsync(Booking booking, Payment payment)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var alreadyBooked = await db.Bookings.AnyAsync(b =>
            b.TurfId == booking.TurfId &&
            b.SlotId == booking.SlotId &&
            b.BookingDate == booking.BookingDate &&
            (b.Status == BookingStatuses.Pending || b.Status == BookingStatuses.Approved));

        if (alreadyBooked)
        {
            await transaction.RollbackAsync();
            return null;
        }

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        payment.BookingId = booking.BookingId;
        db.Payments.Add(payment);
        await db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await QueryWithDetails()
            .FirstAsync(b => b.BookingId == booking.BookingId);
    }

    public async Task UpdateAsync(Booking booking)
    {
        db.Bookings.Update(booking);
        await db.SaveChangesAsync();
    }
}

public class CustomerPaymentRepository(AppDbContext db) : ICustomerPaymentRepository
{
    public Task<List<Payment>> GetByCustomerAsync(Guid customerId) =>
        db.Payments
            .Include(p => p.Booking)
            .Where(p => p.Booking.CustomerId == customerId)
            .OrderByDescending(p => p.PaymentId)
            .ToListAsync();

    public Task<Payment?> GetByIdForCustomerAsync(int paymentId, Guid customerId) =>
        db.Payments
            .Include(p => p.Booking)
            .FirstOrDefaultAsync(p => p.PaymentId == paymentId && p.Booking.CustomerId == customerId);
}
