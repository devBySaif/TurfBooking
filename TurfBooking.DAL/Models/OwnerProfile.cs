namespace TurfBooking.DAL.Models;

public class OwnerProfile
{
    public int OwnerProfileId { get; set; }
    public Guid UserId { get; set; }
    public string BusinessName { get; set; } = "Pacific Ground";
    public string ContactNumber { get; set; } = string.Empty;
    public User User { get; set; } = null!;
}
