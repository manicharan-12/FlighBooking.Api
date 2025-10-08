using FlightBooking.Api.Data;
using FlightBooking.Api.DTOs;
using FlightBooking.Api.Models;
using FlightBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlightBooking.Api.Services;

public class BookingService(AppDbContext db, IEmailService email) : IBookingService
{
    public async Task<Booking> CreateAsync(Guid userId, CreateBookingRequest request)
    {
        var flight = await db.Flights.FirstOrDefaultAsync(f => f.Id == request.FlightId)
                     ?? throw new KeyNotFoundException("Flight not found.");

        if (flight.Status == FlightStatus.Cancelled) throw new InvalidOperationException("Flight is cancelled.");
        if (flight.SeatsAvailable <= 0) throw new InvalidOperationException("No seats available.");

        flight.SeatsAvailable -= 1;

        var booking = new Booking
        {
            UserId = userId,
            FlightId = flight.Id,
            PassengerName = request.PassengerName,
            PassengerEmail = request.PassengerEmail,
            Status = BookingStatus.Confirmed
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        // email notification
        var subject = $"Booking Confirmed - {flight.FlightNumber}";
        var body = $@"
<h3>Booking Confirmation</h3>
<p>Passenger: {booking.PassengerName}</p>
<p>Flight: {flight.FlightNumber} ({flight.Origin} → {flight.Destination})</p>
<p>Departure: {flight.DepartureTime:u}</p>
<p>Booking ID: {booking.Id}</p>
";
        await email.SendAsync(booking.PassengerEmail, subject, body);

        return booking;
    }

    public async Task CancelAsync(Guid userId, Guid bookingId)
    {
        var booking = await db.Bookings.Include(b => b.Flight)
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId)
            ?? throw new KeyNotFoundException("Booking not found.");

        if (booking.Status == BookingStatus.Cancelled) return;

        booking.Status = BookingStatus.Cancelled;
        booking.Flight.SeatsAvailable += 1;

        await db.SaveChangesAsync();

        var subject = $"Booking Cancelled - {booking.Flight.FlightNumber}";
        var body = $@"
<h3>Booking Cancellation</h3>
<p>Passenger: {booking.PassengerName}</p>
<p>Flight: {booking.Flight.FlightNumber} ({booking.Flight.Origin} → {booking.Flight.Destination})</p>
<p>Departure: {booking.Flight.DepartureTime:u}</p>
<p>Booking ID: {booking.Id}</p>
<p>A refund will be processed as per policy.</p>
";
        await email.SendAsync(booking.PassengerEmail, subject, body);
    }

    public Task<List<Booking>> GetMyAsync(Guid userId)
    {
        return db.Bookings
            .Include(b => b.Flight)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookedAt)
            .ToListAsync();
    }
}
