using Microsoft.AspNetCore.Identity;
 using TurfBooking.BLL.DTOs;
 using TurfBooking.BLL.Interfaces;
 using TurfBooking.DAL.Models;
 using TurfBooking.DAL.Repositories;

namespace TurfBooking.BLL.Services;

public class AuthService(IUserRepository users,IOwnerRepository owners,IPasswordHasher<User> hasher):IAuthService {
static OwnerDto Map(User u,OwnerProfile p)=>new(u.UserId,u.FullName,u.Email,u.Phone,p.BusinessName,p.ContactNumber);
 public async Task<OwnerDto?> LoginAsync(LoginDto d){
var u=await users.GetByEmailAsync(d.Email.Trim().ToLowerInvariant());
if(u is null||!u.IsActive||u.Role!=Roles.TurfOwner||hasher.VerifyHashedPassword(u,u.PasswordHash,d.Password)==PasswordVerificationResult.Failed||u.OwnerProfile is null)return null;
return Map(u,u.OwnerProfile);

}
public async Task<OwnerDto?> CurrentAsync(Guid id){
var u=await users.GetAsync(id);
return u?.OwnerProfile is null?null:Map(u,u.OwnerProfile);

}
public async Task<AuthenticatedUserDto?> LoginUserAsync(LoginDto d){
var u=await users.GetByEmailAsync(d.Email.Trim().ToLowerInvariant());
if(u is null||!u.IsActive||hasher.VerifyHashedPassword(u,u.PasswordHash,d.Password)==PasswordVerificationResult.Failed)return null;
if(u.Role==Roles.TurfOwner&&u.OwnerProfile is null)return null;
if(u.Role==Roles.Customer&&u.CustomerProfile is null)return null;
return new AuthenticatedUserDto(u.UserId,u.FullName,u.Email,u.Phone,u.Role);
}
public async Task<AuthenticatedUserDto?> CurrentUserAsync(Guid id){
var u=await users.GetAsync(id);
if(u is null||!u.IsActive)return null;
return new AuthenticatedUserDto(u.UserId,u.FullName,u.Email,u.Phone,u.Role);
}
public async Task<OwnerDto>CreateOwnerAsync(OwnerCreateDto d){
if(await users.GetByEmailAsync(d.Email.Trim().ToLowerInvariant()) is not null)throw new InvalidOperationException("Email already exists.");
var u=new User{
FullName=d.FullName.Trim(),Email=d.Email.Trim().ToLowerInvariant(),Phone=d.Phone.Trim(),Role=Roles.TurfOwner
};
u.PasswordHash=hasher.HashPassword(u,d.Password);
await users.AddAsync(u);
var p=new OwnerProfile{
UserId=u.UserId,BusinessName=string.IsNullOrWhiteSpace(d.BusinessName)?"Pacific Ground":d.BusinessName.Trim(),ContactNumber=u.Phone
};
await owners.AddAsync(p);
return Map(u,p);

} 
}
public class OwnerService(ITurfRepository turf,ITimeSlotRepository slots,IBookingRepository bookings,IPaymentRepository payments):IOwnerService {
static TurfDto T(Turf x)=>new(x.TurfId,x.Name,x.Location,x.Description,x.PricePerHour,x.Capacity,x.IsAvailable);
 static SlotDto S(TimeSlot x)=>new(x.SlotId,x.Day,x.StartTime,x.EndTime,x.IsActive);
 static BookingDto B(Booking x)=>new(x.BookingId,x.BookingDate,x.Status,x.TotalAmount,x.SlotId,x.Slot.StartTime,x.Slot.EndTime,x.CustomerId,x.Customer.FullName,x.Customer.Email,x.Customer.Phone);
 static PaymentDto P(Payment x)=>new(x.PaymentId,x.BookingId,x.Amount,x.PaymentMethod,x.PaymentStatus,x.PaymentDate,x.Booking.Customer.FullName);
 static string NormalizeDay(string day){
if(!Enum.TryParse<DayOfWeek>(day.Trim(),true,out var parsed))throw new InvalidOperationException("Invalid day. Use Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, or Saturday.");
return parsed.ToString();
}
 public async Task<TurfDto>TurfAsync()=>T(await turf.GetAsync()??throw new InvalidOperationException("Turf not initialized."));
 public async Task<TurfDto>UpdateTurfAsync(TurfUpdateDto d){
var x=await turf.GetAsync()??throw new InvalidOperationException("Turf not initialized.");
x.Location=d.Location.Trim();
x.Description=d.Description?.Trim();
x.PricePerHour=d.PricePerHour;
x.Capacity=d.Capacity;
x.IsAvailable=d.IsAvailable;
await turf.UpdateAsync(x);
return T(x);

}
public async Task<List<SlotDto>>SlotsAsync(string? day=null)=>(await slots.GetAllAsync(string.IsNullOrWhiteSpace(day)?null:NormalizeDay(day))).Select(S).ToList();
public async Task<List<SlotDto>>AvailableSlotsAsync(DateOnly date)=>(await slots.GetAvailableByDateAsync(date)).Select(S).ToList();
 public async Task<SlotDto?>SlotAsync(int id){
var x=await slots.GetAsync(id);
return x is null?null:S(x);

} async Task Validate(string day,TimeOnly a,TimeOnly b,int? id=null){
if(a>=b)throw new InvalidOperationException("End time must be after start time.");
if((await slots.GetAllAsync(day)).Any(x=>x.SlotId!=id&&a<x.EndTime&&b>x.StartTime))throw new InvalidOperationException($"Time slot overlaps an existing slot on {day}.");

}
public async Task<SlotDto>AddSlotAsync(SlotCreateDto d){
var day=NormalizeDay(d.Day);
await Validate(day,d.StartTime,d.EndTime);
var x=new TimeSlot{
TurfId=(await turf.GetAsync()??throw new InvalidOperationException()).TurfId,Day=day,StartTime=d.StartTime,EndTime=d.EndTime
};
await slots.AddAsync(x);
return S(x);

}
public async Task<SlotDto?>UpdateSlotAsync(int id,SlotUpdateDto d){
var x=await slots.GetAsync(id);
if(x is null)return null;
var day=NormalizeDay(d.Day);
await Validate(day,d.StartTime,d.EndTime,id);
x.Day=day;
x.StartTime=d.StartTime;
x.EndTime=d.EndTime;
await slots.UpdateAsync(x);
return S(x);

}
public async Task<SlotDto?>SetSlotStatusAsync(int id,bool a){
var x=await slots.GetAsync(id);
if(x is null)return null;
x.IsActive=a;
await slots.UpdateAsync(x);
return S(x);

}
public async Task<List<BookingDto>>BookingsAsync()=>(await bookings.GetAllAsync()).Select(B).ToList();
 public async Task<BookingDto?>BookingAsync(int id){
var x=await bookings.GetAsync(id);
return x is null?null:B(x);

}
public async Task<BookingDto?>SetBookingAsync(int id,string st){
var x=await bookings.GetAsync(id);
if(x is null)return null;
if(x.Status!=BookingStatuses.Pending)throw new InvalidOperationException("Only pending bookings can be updated.");
x.Status=st;
await bookings.UpdateAsync(x);
return B(x);

}
public async Task<List<PaymentDto>>PaymentsAsync()=>(await payments.GetAllAsync()).Select(P).ToList();
 public async Task<PaymentDto?>PaymentAsync(int id){
var x=await payments.GetAsync(id);
return x is null?null:P(x);

}
public async Task<PaymentDto?>ConfirmPaymentAsync(int id,string m){
var x=await payments.GetAsync(id);
if(x is null)return null;
if(x.PaymentStatus=="Paid")throw new InvalidOperationException("Payment is already paid.");
x.PaymentMethod="Cash";
x.PaymentStatus="Paid";
x.PaymentDate=DateTime.UtcNow;
await payments.UpdateAsync(x);
return P(x);

} 
}


