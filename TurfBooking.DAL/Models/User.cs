namespace TurfBooking.DAL.Models;

public class User
{
    public Guid UserId { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public OwnerProfile? OwnerProfile { get; set; }
    public CustomerProfile? CustomerProfile { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
