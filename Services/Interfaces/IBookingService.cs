using FlightBooking.Api.DTOs;
using FlightBooking.Api.Models;

namespace FlightBooking.Api.Services.Interfaces;

public interface IBookingService
{
    Task<Booking> CreateAsync(Guid userId, CreateBookingRequest request);
    Task CancelAsync(Guid userId, Guid bookingId);
    Task<List<Booking>> GetMyAsync(Guid userId);
}
