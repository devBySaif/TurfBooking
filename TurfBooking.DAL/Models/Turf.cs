namespace TurfBooking.DAL.Models;

public class Turf
{
    public int TurfId { get; set; }
    public string Name { get; set; } = "Pacific Ground";
    public string Location { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerHour { get; set; }
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; } = true;
    public ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
