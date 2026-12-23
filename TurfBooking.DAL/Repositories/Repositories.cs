using Microsoft.EntityFrameworkCore;

using TurfBooking.DAL.EF;

using TurfBooking.DAL.Models;

namespace TurfBooking.DAL.Repositories;

public interface IUserRepository {
 Task<User?> GetByEmailAsync(string email);
 Task<User?> GetAsync(Guid id);
 Task AddAsync(User user);
 Task UpdateAsync(User user);
 
}
public interface IOwnerRepository {
 Task<OwnerProfile?> GetAsync(Guid userId);
 Task AddAsync(OwnerProfile profile);
 
}
public interface ITurfRepository {
 Task<Turf?> GetAsync();
 Task UpdateAsync(Turf turf);
 
}
public interface ITimeSlotRepository {
 Task<List<TimeSlot>> GetAllAsync(string? day = null);
 Task<List<TimeSlot>> GetAvailableByDateAsync(DateOnly date);
 Task<TimeSlot?> GetAsync(int id);
 Task AddAsync(TimeSlot slot);
 Task UpdateAsync(TimeSlot slot);
 
}
public interface IBookingRepository {
 Task<List<Booking>> GetAllAsync();
 Task<Booking?> GetAsync(int id);
 Task UpdateAsync(Booking booking);
 
}
public interface IPaymentRepository {
 Task<List<Payment>> GetAllAsync();
 Task<Payment?> GetAsync(int id);
 Task UpdateAsync(Payment payment);
 
}
public class UserRepository(AppDbContext db):IUserRepository {
public Task<User?> GetByEmailAsync(string e)=>db.Users.Include(x=>x.OwnerProfile).Include(x=>x.CustomerProfile).FirstOrDefaultAsync(x=>x.Email==e);
 public Task<User?> GetAsync(Guid id)=>db.Users.Include(x=>x.OwnerProfile).Include(x=>x.CustomerProfile).FirstOrDefaultAsync(x=>x.UserId==id);
 public async Task AddAsync(User u){
db.Users.Add(u);
await db.SaveChangesAsync();

}
 public async Task UpdateAsync(User u){
db.Users.Update(u);
await db.SaveChangesAsync();

} 
}
public class OwnerRepository(AppDbContext db):IOwnerRepository {
public Task<OwnerProfile?> GetAsync(Guid id)=>db.OwnerProfiles.Include(x=>x.User).FirstOrDefaultAsync(x=>x.UserId==id);
 public async Task AddAsync(OwnerProfile p){
db.OwnerProfiles.Add(p);
await db.SaveChangesAsync();

} 
}
public class TurfRepository(AppDbContext db):ITurfRepository {
public Task<Turf?> GetAsync()=>db.Turfs.SingleOrDefaultAsync();
 public async Task UpdateAsync(Turf t){
db.Turfs.Update(t);
await db.SaveChangesAsync();

} 
}
public class TimeSlotRepository(AppDbContext db):ITimeSlotRepository {
 public Task<List<TimeSlot>> GetAllAsync(string? day = null){
  var q = db.TimeSlots.AsQueryable();
  if(!string.IsNullOrWhiteSpace(day)) q = q.Where(x => x.Day == day);
  return q.OrderBy(x => x.Day).ThenBy(x => x.StartTime).ToListAsync();
 }
 public Task<List<TimeSlot>> GetAvailableByDateAsync(DateOnly date){
  var dayName = date.DayOfWeek.ToString();
  return db.TimeSlots
   .Where(s => s.Day == dayName && s.IsActive &&
    !db.Bookings.Any(b => b.SlotId == s.SlotId && b.BookingDate == date &&
     (b.Status == BookingStatuses.Pending || b.Status == BookingStatuses.Approved)))
   .OrderBy(s => s.StartTime)
   .ToListAsync();
 }
 public Task<TimeSlot?> GetAsync(int id)=>db.TimeSlots.FindAsync(id).AsTask();
 public async Task AddAsync(TimeSlot s){
db.TimeSlots.Add(s);
await db.SaveChangesAsync();

}
public async Task UpdateAsync(TimeSlot s){
db.TimeSlots.Update(s);
await db.SaveChangesAsync();

} 
}
public class BookingRepository(AppDbContext db):IBookingRepository {
 IQueryable<Booking> Q()=>db.Bookings.Include(x=>x.Customer).Include(x=>x.Slot).Include(x=>x.Payment);
 public Task<List<Booking>> GetAllAsync()=>Q().OrderByDescending(x=>x.BookingDate).ToListAsync();
 public Task<Booking?> GetAsync(int id)=>Q().FirstOrDefaultAsync(x=>x.BookingId==id);
 public async Task UpdateAsync(Booking x){
db.Bookings.Update(x);
await db.SaveChangesAsync();

} 
}
public class PaymentRepository(AppDbContext db):IPaymentRepository {
 IQueryable<Payment> Q()=>db.Payments.Include(x=>x.Booking).ThenInclude(x=>x.Customer);
 public Task<List<Payment>> GetAllAsync()=>Q().OrderByDescending(x=>x.PaymentId).ToListAsync();
 public Task<Payment?> GetAsync(int id)=>Q().FirstOrDefaultAsync(x=>x.PaymentId==id);
 public async Task UpdateAsync(Payment x){
db.Payments.Update(x);
await db.SaveChangesAsync();

} 
}


