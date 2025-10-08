# Flight Booking System (ASP.NET Core Web API - .NET 9)

Simple backend for flights, bookings, auth, exception handling, and email notifications.

## Folder Structure

FlightBooking.Api/
├─ Controllers/
│  ├─ AuthController.cs
│  ├─ FlightsController.cs
│  └─ BookingsController.cs
├─ Data/
│  ├─ AppDbContext.cs
│  └─ SeedData.cs
├─ DTOs/
│  ├─ AuthDtos.cs
│  ├─ BookingDtos.cs
│  └─ FlightDtos.cs
├─ Middleware/
│  └─ ExceptionMiddleware.cs
├─ Models/
│  ├─ Booking.cs
│  ├─ Flight.cs
│  └─ User.cs
├─ Services/
│  ├─ Interfaces/
│  │  ├─ IAuthService.cs
│  │  ├─ IBookingService.cs
│  │  ├─ IEmailService.cs
│  │  └─ IFlightService.cs
│  ├─ AuthService.cs
│  ├─ BookingService.cs
│  ├─ EmailService.cs
│  ├─ JwtTokenService.cs
│  └─ FlightService.cs
├─ appsettings.json
├─ FlightBooking.Api.csproj
└─ Program.cs

## Required Packages

- Microsoft.EntityFrameworkCore (9.0.0)
- Microsoft.EntityFrameworkCore.SqlServer (9.0.0)
- Microsoft.EntityFrameworkCore.Design (9.0.0)
- Microsoft.AspNetCore.Authentication.JwtBearer (9.0.0)
- Swashbuckle.AspNetCore (6.6.2)
- BCrypt.Net-Next (4.0.3)
- MailKit (4.6.0)

These are already referenced in the .csproj. If building locally, ensure .NET 9 SDK is installed.

## Configuration

Update `appsettings.json`:
- ConnectionStrings: Use an MS SQL Server connection string, for example:
  - `Server=localhost;Database=FlightBookingDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;MultipleActiveResultSets=True`
- Jwt: Replace Key with a long random secret
- Email: Provide valid SMTP credentials (or a dev sandbox)

> Note: The app calls `EnsureCreatedAsync()` at startup to initialize the schema on SQL Server for this sample. If you later add EF migrations, switch to `MigrateAsync()` in Program.cs.

## Auth

- POST /api/auth/register
- POST /api/auth/login
- GET /api/auth/me (Bearer token required)

## Flights

- GET /api/flights?origin=SFO&destination=LAX&date=2025-10-01
- GET /api/flights/{id}
- POST /api/flights (Authorize)
- PUT /api/flights/{id} (Authorize)
- DELETE /api/flights/{id} (Authorize)

## Bookings (Bearer token required)

- POST /api/bookings
- DELETE /api/bookings/{id}
- GET /api/bookings/me

Emails are sent on booking confirmation and cancellation.
