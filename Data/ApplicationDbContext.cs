using Microsoft.EntityFrameworkCore;
using WebApplication.Entities;

namespace WebApplication.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Booking> Bookings => Set<Booking>();

    public DbSet<Room> Rooms => Set<Room>();

    public DbSet<Service> Services => Set<Service>();

    public DbSet<Guest> Guests => Set<Guest>();

    public DbSet<BookingService> BookingServices => Set<BookingService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Guest>(entity =>
        {
            entity.ToTable("Guests");

            entity.Property(guest => guest.FirstName)
                .HasColumnType("varchar(50)");

            entity.Property(guest => guest.LastName)
                .HasColumnType("varchar(100)");

            entity.Property(guest => guest.Email)
                .HasColumnType("varchar(100)");

            entity.Property(guest => guest.Phone)
                .HasColumnType("varchar(9)");
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.ToTable("Rooms");

            entity.Property(room => room.Type)
                .HasColumnType("varchar(100)");

            entity.Property(room => room.Status)
                .HasColumnType("varchar(100)");

            entity.Property(room => room.PricePerNight)
                .HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("Services");

            entity.Property(service => service.Name)
                .HasColumnType("varchar(100)");

            entity.Property(service => service.Description)
                .HasColumnType("varchar(100)");

            entity.Property(service => service.Price)
                .HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("Bookings");

            entity.Property(booking => booking.CheckIn)
                .HasColumnType("date");

            entity.Property(booking => booking.CheckOut)
                .HasColumnType("date");

            entity.HasOne(booking => booking.Guest)
                .WithMany(guest => guest.Bookings)
                .HasForeignKey(booking => booking.GuestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(booking => booking.Room)
                .WithMany(room => room.Bookings)
                .HasForeignKey(booking => booking.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BookingService>(entity =>
        {
            entity.ToTable("Booking_Services");

            entity.HasKey(bookingService => new { bookingService.BookingId, bookingService.ServiceId });

            entity.Property(bookingService => bookingService.ServiceDate)
                .HasColumnType("date");

            entity.HasOne(bookingService => bookingService.Booking)
                .WithMany(booking => booking.BookingServices)
                .HasForeignKey(bookingService => bookingService.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(bookingService => bookingService.Service)
                .WithMany(service => service.BookingServices)
                .HasForeignKey(bookingService => bookingService.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
