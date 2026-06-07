using System.ComponentModel.DataAnnotations;

namespace WebApplication.Entities;

public sealed class BookingService
{
    [Required]
    public int BookingId { get; set; }

    [Required]
    public int ServiceId { get; set; }

    [Required]
    public Booking Booking { get; set; } = null!;

    [Required]
    public Service Service { get; set; } = null!;

    [Required]
    public DateOnly ServiceDate { get; set; }
}
