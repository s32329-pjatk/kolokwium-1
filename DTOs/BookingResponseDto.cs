namespace WebApplication.DTOs;

public sealed record BookingResponseDto(
    int BookingId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int RoomNumber,
    IReadOnlyCollection<BookingServiceResponseDto> BookingServices);
