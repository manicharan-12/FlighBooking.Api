using FlightBooking.Api.Models;

namespace FlightBooking.Api.Services.Interfaces;

public interface IJwtTokenService
{
    string CreateToken(User user);
}
