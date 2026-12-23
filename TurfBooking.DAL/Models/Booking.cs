namespace TurfBooking.DAL.Models;

public class Booking
{
    public int BookingId { get; set; }
    public Guid CustomerId { get; set; }
    public int TurfId { get; set; }
    public int SlotId { get; set; }
    public DateOnly BookingDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = BookingStatuses.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public User Customer { get; set; } = null!;
    public Turf Turf { get; set; } = null!;
    public TimeSlot Slot { get; set; } = null!;
    public Payment? Payment { get; set; }
}
