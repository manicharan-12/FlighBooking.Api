using FlightBooking.Api.Data;
using FlightBooking.Api.DTOs;
using FlightBooking.Api.Models;
using FlightBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlightBooking.Api.Services;

public class FlightService(AppDbContext db) : IFlightService
{
    public async Task<Flight> CreateAsync(FlightCreateRequest request)
    {
        var flight = new Flight
        {
            FlightNumber = request.FlightNumber,
            Origin = request.Origin,
            Destination = request.Destination,
            DepartureTime = request.DepartureTime,
            ArrivalTime = request.ArrivalTime,
            Capacity = request.Capacity,
            SeatsAvailable = request.Capacity
        };
        db.Flights.Add(flight);
        await db.SaveChangesAsync();
        return flight;
    }

    public Task<Flight?> GetAsync(Guid id) => db.Flights.FirstOrDefaultAsync(f => f.Id == id);

    public async Task<List<Flight>> SearchAsync(string? origin, string? destination, DateTime? date)
    {
        var q = db.Flights.AsQueryable();
        if (!string.IsNullOrWhiteSpace(origin)) q = q.Where(f => f.Origin == origin);
        if (!string.IsNullOrWhiteSpace(destination)) q = q.Where(f => f.Destination == destination);
        if (date.HasValue)
        {
            var d = date.Value.Date;
            q = q.Where(f => f.DepartureTime.Date == d);
        }
        return await q.OrderBy(f => f.DepartureTime).ToListAsync();
    }

    public async Task<Flight> UpdateAsync(Guid id, FlightUpdateRequest request)
    {
        var flight = await db.Flights.FirstOrDefaultAsync(f => f.Id == id) ?? throw new KeyNotFoundException("Flight not found.");
        flight.FlightNumber = request.FlightNumber;
        flight.Origin = request.Origin;
        flight.Destination = request.Destination;
        flight.DepartureTime = request.DepartureTime;
        flight.ArrivalTime = request.ArrivalTime;
        flight.Capacity = request.Capacity;
        flight.Status = request.Status;

        // adjust seats available if capacity shrinks (simple guard)
        if (flight.SeatsAvailable > flight.Capacity) flight.SeatsAvailable = flight.Capacity;

        await db.SaveChangesAsync();
        return flight;
    }

    public async Task DeleteAsync(Guid id)
    {
        var flight = await db.Flights.FirstOrDefaultAsync(f => f.Id == id) ?? throw new KeyNotFoundException("Flight not found.");
        db.Flights.Remove(flight);
        await db.SaveChangesAsync();
    }
}
