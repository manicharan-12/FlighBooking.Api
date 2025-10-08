using FlightBooking.Api.DTOs;
using FlightBooking.Api.Models;

namespace FlightBooking.Api.Services.Interfaces;

public interface IFlightService
{
    Task<Flight> CreateAsync(FlightCreateRequest request);
    Task<Flight?> GetAsync(Guid id);
    Task<List<Flight>> SearchAsync(string? origin, string? destination, DateTime? date);
    Task<Flight> UpdateAsync(Guid id, FlightUpdateRequest request);
    Task DeleteAsync(Guid id);
}
