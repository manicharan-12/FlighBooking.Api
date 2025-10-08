namespace FlightBooking.Api.Services.Interfaces;

public enum TicketType { ETicket, BoardingPass }

public interface ITicketService
{
    Task<byte[]> GenerateTicketPdfAsync(Guid bookingId, TicketType type);
}
