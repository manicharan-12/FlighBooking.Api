namespace FlightBooking.Api.Models;

public enum FlightStatus
{
    Scheduled,
    Delayed,
    Cancelled
}

public class Flight
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FlightNumber { get; set; } = default!;
    public string Origin { get; set; } = default!;
    public string Destination { get; set; } = default!;
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public int Capacity { get; set; }
    public int SeatsAvailable { get; set; }
    public FlightStatus Status { get; set; } = FlightStatus.Scheduled;
}
