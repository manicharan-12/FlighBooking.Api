using FlightBooking.Api.DTOs;
using FlightBooking.Api.Models;

namespace FlightBooking.Api.Services.Interfaces;

public interface IAuthService
{
    Task<User> RegisterAsync(RegisterRequest request);
    Task<User> ValidateUserAsync(string email, string password);
    Task<User?> GetByIdAsync(Guid id);
}
