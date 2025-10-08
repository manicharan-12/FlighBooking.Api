using FlightBooking.Api.DTOs;
using FlightBooking.Api.Models;
using FlightBooking.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController(IFlightService flights) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<Flight>>> Search([FromQuery] string? origin, [FromQuery] string? destination, [FromQuery] DateTime? date)
    {
        var list = await flights.SearchAsync(origin, destination, date);
        return Ok(list);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<Flight>> Get(Guid id)
    {
        var flight = await flights.GetAsync(id);
        return flight is null ? NotFound() : Ok(flight);
    }

    [HttpPost]
    [Authorize] // optionally restrict to admins; for simplicity all authenticated can create
    public async Task<ActionResult<Flight>> Create(FlightCreateRequest request)
    {
        var created = await flights.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<Flight>> Update(Guid id, FlightUpdateRequest request)
    {
        var updated = await flights.UpdateAsync(id, request);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        await flights.DeleteAsync(id);
        return NoContent();
    }
}
