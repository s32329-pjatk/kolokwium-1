namespace WebApplication.DTOs;

public sealed record BookingServiceResponseDto(DateOnly ServiceDate, string Name, decimal Price);
