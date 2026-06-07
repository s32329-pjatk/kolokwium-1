namespace WebApplication.DTOs;

public sealed record GuestResponseDto(
    int GuestId,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    IReadOnlyCollection<BookingResponseDto> Bookings);
