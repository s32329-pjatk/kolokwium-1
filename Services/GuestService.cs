using Microsoft.EntityFrameworkCore;
using WebApplication.Data;
using WebApplication.DTOs;
using WebApplication.Entities;
using WebApplication.Exceptions;

namespace WebApplication.Services.Guests;

public sealed class GuestService(ApplicationDbContext dbContext)
{
    public async Task<IReadOnlyList<GuestResponseDto>> GetGuests(string? lastName)
    {
        var query = CreateGuestQuery();

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            var cleanedLastName = lastName.Trim();
            query = query.Where(guest => EF.Functions.Like(guest.LastName, $"{cleanedLastName}%"));
        }

        var guests = await query
            .OrderBy(guest => guest.GuestId)
            .ToListAsync();

        return guests
            .Select(MapGuest)
            .ToArray();
    }

    public async Task<GuestResponseDto?> GetGuestById(int id)
    {
        var guest = await CreateGuestQuery()
            .FirstOrDefaultAsync(entity => entity.GuestId == id);

        if (guest is null)
        {
            return null;
        }

        return MapGuest(guest);
    }

    public async Task<GuestResponseDto> CreateGuest(UpsertGuestRequest request)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        var roomExists = await dbContext.Rooms
            .AnyAsync(room => room.RoomId == request.Booking.RoomId);

        if (!roomExists)
        {
            throw new EntityNotFoundException(nameof(Room), request.Booking.RoomId);
        }

        var guest = new Guest
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim()
        };

        var booking = new Booking
        {
            Guest = guest,
            RoomId = request.Booking.RoomId,
            CheckIn = request.Booking.CheckIn,
            CheckOut = request.Booking.CheckOut
        };

        dbContext.Guests.Add(guest);
        dbContext.Bookings.Add(booking);

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        return (await GetGuestById(guest.GuestId))!;
    }

    private IQueryable<Guest> CreateGuestQuery()
    {
        return dbContext.Guests
            .AsNoTracking()
            .Include(guest => guest.Bookings)
                .ThenInclude(booking => booking.Room)
            .Include(guest => guest.Bookings)
                .ThenInclude(booking => booking.BookingServices)
                .ThenInclude(bookingService => bookingService.Service);
    }

    private static GuestResponseDto MapGuest(Guest guest)
    {
        return new GuestResponseDto(
            guest.GuestId,
            guest.FirstName,
            guest.LastName,
            guest.Email,
            guest.Phone,
            guest.Bookings
                .OrderBy(booking => booking.BookingId)
                .Select(MapBooking)
                .ToArray());
    }

    private static BookingResponseDto MapBooking(Booking booking)
    {
        return new BookingResponseDto(
            booking.BookingId,
            booking.CheckIn,
            booking.CheckOut,
            booking.Room?.RoomNumber ?? 0,
            booking.BookingServices
                .OrderBy(bookingService => bookingService.ServiceDate)
                .ThenBy(bookingService => bookingService.ServiceId)
                .Select(MapBookingService)
                .ToArray());
    }

    private static BookingServiceResponseDto MapBookingService(BookingService bookingService)
    {
        return new BookingServiceResponseDto(
            bookingService.ServiceDate,
            bookingService.Service?.Name ?? string.Empty,
            bookingService.Service?.Price ?? decimal.Zero);
    }
}
