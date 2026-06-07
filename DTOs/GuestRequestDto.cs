using System.ComponentModel.DataAnnotations;

namespace WebApplication.DTOs;

public sealed class UpsertGuestRequest
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; init; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{9}$")]
    public string Phone { get; init; } = string.Empty;

    [Required]
    public UpsertBookingRequest Booking { get; init; } = new();
}

public sealed class UpsertBookingRequest
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; init; }

    public DateOnly CheckIn { get; init; }

    public DateOnly CheckOut { get; init; }
}
