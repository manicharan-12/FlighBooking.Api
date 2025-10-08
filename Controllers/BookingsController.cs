using System.Security.Claims;
using System.Text;
using FlightBooking.Api.DTOs;
using FlightBooking.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController(IBookingService bookings, ITicketService tickets) : ControllerBase
{
    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpPost]
    public async Task<ActionResult> Create(CreateBookingRequest request)
    {
        var userId = GetUserId();
        var booking = await bookings.CreateAsync(userId, request);
        return Ok(new
        {
            booking.Id,
            booking.Status,
            booking.PassengerName,
            booking.PassengerEmail,
            booking.FlightId
        });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var userId = GetUserId();
        await bookings.CancelAsync(userId, id);
        return NoContent();
    }

    [HttpGet("{id:guid}/ticket")]
    public async Task<IActionResult> DownloadTicket(Guid id)
    {
        var userId = GetUserId();
        // Optionally validate ownership here inside service or controller
        var pdf = await tickets.GenerateTicketPdfAsync(id, TicketType.ETicket);
        return File(pdf, "application/pdf", $"ticket-{id}.pdf");
    }

    [HttpGet("{id:guid}/boarding-pass")]
    public async Task<IActionResult> DownloadBoardingPass(Guid id)
    {
        var userId = GetUserId();
        var pdf = await tickets.GenerateTicketPdfAsync(id, TicketType.BoardingPass);
        return File(pdf, "application/pdf", $"boarding-pass-{id}.pdf");
    }

    [HttpGet("me")]
    public async Task<ActionResult<List<BookingResponse>>> MyBookings()
    {
        var userId = GetUserId();
        var items = await bookings.GetMyAsync(userId);
        var resp = items.Select(b => new BookingResponse(
            b.Id,
            b.FlightId,
            b.Flight.FlightNumber,
            b.Flight.DepartureTime,
            b.PassengerName,
            b.PassengerEmail,
            b.Status.ToString(),
            b.PaymentStatus.ToString()
        )).ToList();

        return Ok(resp);
    }
}
