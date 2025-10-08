using System.Security.Claims;
using FlightBooking.Api.DTOs;
using FlightBooking.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService auth, IJwtTokenService jwt) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var user = await auth.RegisterAsync(request);
        var token = jwt.CreateToken(user);
        return Ok(new AuthResponse(token, user.Email, user.Name, user.IsAdmin));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await auth.ValidateUserAsync(request.Email, request.Password);
        var token = jwt.CreateToken(user);
        return Ok(new AuthResponse(token, user.Email, user.Name, user.IsAdmin));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<AuthResponse>> Me()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (sub is null) return Unauthorized();

        var userId = Guid.Parse(sub);
        var user = await auth.GetByIdAsync(userId) ?? return Unauthorized();

        var token = jwt.CreateToken(user);
        return Ok(new AuthResponse(token, user.Email, user.Name, user.IsAdmin));
    }
}
