using Microsoft.EntityFrameworkCore;
using TurfBooking.DAL.Models;

namespace TurfBooking.DAL.EF;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<OwnerProfile> OwnerProfiles => Set<OwnerProfile>();
    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
    public DbSet<Turf> Turfs => Set<Turf>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.UserId);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.FullName).HasMaxLength(150).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(200).IsRequired();
            entity.Property(u => u.Phone).HasMaxLength(30);
            entity.Property(u => u.Role).HasMaxLength(50).IsRequired();

            entity.HasOne(u => u.OwnerProfile)
                .WithOne(o => o.User)
                .HasForeignKey<OwnerProfile>(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(u => u.CustomerProfile)
                .WithOne(c => c.User)
                .HasForeignKey<CustomerProfile>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OwnerProfile>(entity =>
        {
            entity.HasKey(o => o.OwnerProfileId);
            entity.HasIndex(o => o.UserId).IsUnique();
            entity.Property(o => o.BusinessName).HasMaxLength(150).IsRequired();
            entity.Property(o => o.ContactNumber).HasMaxLength(30);
        });

        modelBuilder.Entity<CustomerProfile>(entity =>
        {
            entity.HasKey(c => c.CustomerProfileId);
            entity.HasIndex(c => c.UserId).IsUnique();
            entity.Property(c => c.Address).HasMaxLength(300);
            entity.Property(c => c.PreferredPosition).HasMaxLength(50);
        });

        modelBuilder.Entity<Turf>(entity =>
        {
            entity.HasKey(t => t.TurfId);
            entity.Property(t => t.Name).HasMaxLength(150).IsRequired();
            entity.Property(t => t.Location).HasMaxLength(250).IsRequired();
            entity.Property(t => t.PricePerHour).HasPrecision(18, 2);
        });

        modelBuilder.Entity<TimeSlot>(entity =>
        {
            entity.HasKey(s => s.SlotId);
            entity.Property(s => s.Day).HasMaxLength(20).IsRequired();

            entity.HasOne(s => s.Turf)
                .WithMany(t => t.TimeSlots)
                .HasForeignKey(s => s.TurfId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(b => b.BookingId);
            entity.Property(b => b.TotalAmount).HasPrecision(18, 2);
            entity.Property(b => b.Status).HasMaxLength(50).IsRequired();

            entity.HasOne(b => b.Customer)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Turf)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TurfId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Slot)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.SlotId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Payment)
                .WithOne(p => p.Booking)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.PaymentId);
            entity.HasIndex(p => p.BookingId).IsUnique();
            entity.Property(p => p.Amount).HasPrecision(18, 2);
            entity.Property(p => p.PaymentMethod).HasMaxLength(50).IsRequired();
            entity.Property(p => p.PaymentStatus).HasMaxLength(50).IsRequired();
        });
    }
}
