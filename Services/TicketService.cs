using FlightBooking.Api.Data;
using FlightBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FlightBooking.Api.Services;

public class TicketService(AppDbContext db) : ITicketService
{
    static TicketService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> GenerateTicketPdfAsync(Guid bookingId, TicketType type)
    {
        var booking = await db.Bookings
            .Include(b => b.Flight)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking is null) throw new KeyNotFoundException("Booking not found");

        var docTitle = type == TicketType.ETicket ? "E‑Ticket" : "Boarding Pass";

        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(36);
                page.Size(PageSizes.A4);
                page.Header().Text($"Flight Booking · {docTitle}").SemiBold().FontSize(20);
                page.Content().Column(col =>
                {
                    col.Item().Text($"Booking ID: {booking.Id}");
                    col.Item().Text($"Passenger: {booking.PassengerName} ({booking.PassengerEmail})");
                    col.Item().Text($"User Email: {booking.User.Email}");
                    col.Item().Text($"Status: {booking.Status} | Payment: {booking.PaymentStatus}");
                    col.Item().Text(" ");
                    col.Item().Text($"Flight: {booking.Flight.FlightNumber}");
                    col.Item().Text($"Route: {booking.Flight.Origin} → {booking.Flight.Destination}");
                    col.Item().Text($"Departure: {booking.Flight.DepartureTime:u}");
                    col.Item().Text($"Arrival: {booking.Flight.ArrivalTime:u}");
                    col.Item().Text($"Seat Status: {booking.Flight.SeatsAvailable}/{booking.Flight.Capacity} available");
                    col.Item().Text($"Flight Status: {booking.Flight.Status}");
                    if (type == TicketType.BoardingPass)
                    {
                        col.Item().Text(" ");
                        col.Item().Text("Boarding Group: A");
                        col.Item().Text("Gate: 12");
                        col.Item().Text("Boarding Time: 45 minutes before departure");
                    }
                });
                page.Footer().AlignCenter().Text("Thank you for flying with us.");
            });
        }).GeneratePdf();

        return bytes;
    }
}
