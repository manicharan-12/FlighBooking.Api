using FlightBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightBooking.Api.Data;

public static class SeedData
{
    public static async Task EnsureSeedAsync(AppDbContext db)
    {
        if (!await db.Users.AnyAsync())
        {
            var admin = new User
            {
                Id = Guid.NewGuid(),
                Name = "Admin",
                Email = "admin@flight.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                IsAdmin = true,
                CreatedAt = DateTime.UtcNow
            };
            db.Users.Add(admin);
        }

        if (!await db.Flights.AnyAsync())
        {
            db.Flights.AddRange([
                new Flight
                {
                    Id = Guid.NewGuid(),
                    FlightNumber = "FB101",
                    Origin = "SFO",
                    Destination = "LAX",
                    DepartureTime = DateTime.UtcNow.AddDays(1).AddHours(3),
                    ArrivalTime = DateTime.UtcNow.AddDays(1).AddHours(4.5),
                    Capacity = 120,
                    SeatsAvailable = 120,
                    Status = FlightStatus.Scheduled
                },
                new Flight
                {
                    Id = Guid.NewGuid(),
                    FlightNumber = "FB202",
                    Origin = "JFK",
                    Destination = "ORD",
                    DepartureTime = DateTime.UtcNow.AddDays(1).AddHours(6),
                    ArrivalTime = DateTime.UtcNow.AddDays(1).AddHours(8),
                    Capacity = 150,
                    SeatsAvailable = 150,
                    Status = FlightStatus.Scheduled
                }
            ]);
        }

        await db.SaveChangesAsync();
    }
}
