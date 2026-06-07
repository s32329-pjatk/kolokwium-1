using Microsoft.AspNetCore.Mvc;
using WebApplication.DTOs;
using WebApplication.Exceptions;
using WebApplication.Services.Guests;

namespace WebApplication.Controllers;

[ApiController]
[Route("api/guests")]
public sealed class GuestsController(GuestService guestService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<GuestResponseDto>> GetGuests([FromQuery] string? lastName)
    {
        return guestService.GetGuests(lastName);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GuestResponseDto>> GetGuestById(int id)
    {
        var guest = await guestService.GetGuestById(id);

        if (guest is null)
        {
            return NotFound(new { message = $"Guest with id {id} was not found." });
        }

        return Ok(guest);
    }

    [HttpPost]
    public async Task<ActionResult<GuestResponseDto>> CreateGuest([FromBody] UpsertGuestRequest request)
    {
        if (request.Booking.CheckIn > request.Booking.CheckOut)
        {
            return BadRequest(new { message = "Checkin date cannot be later than checkout date." });
        }

        try
        {
            var createdGuest = await guestService.CreateGuest(request);
            return CreatedAtAction(nameof(GetGuestById), new { id = createdGuest.GuestId }, createdGuest);
        }
        catch (EntityNotFoundException)
        {
            return NotFound(new { message = $"Room with id {request.Booking.RoomId} was not found." });
        }
    }
}
