namespace TurfBooking.DAL.Models;

public class TimeSlot
{
    public int SlotId { get; set; }
    public int TurfId { get; set; }
    public string Day { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public bool IsActive { get; set; } = true;
    public Turf Turf { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
