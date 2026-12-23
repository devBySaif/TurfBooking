namespace TurfBooking.DAL.Models;

public class CustomerProfile
{
    public int CustomerProfileId { get; set; }
    public Guid UserId { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? PreferredPosition { get; set; }
    public User User { get; set; } = null!;
}
