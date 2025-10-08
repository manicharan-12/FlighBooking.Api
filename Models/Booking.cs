namespace FlightBooking.Api.Models;

public enum BookingStatus
{
    Confirmed,
    Cancelled
}

public enum PaymentStatus
{
    Paid,
    Refunded
}

public class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public Guid FlightId { get; set; }
    public Flight Flight { get; set; } = default!;

    public string PassengerName { get; set; } = default!;
    public string PassengerEmail { get; set; } = default!;
    public DateTime BookedAt { get; set; } = DateTime.UtcNow;
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Paid;
    public DateTime? RefundedAt { get; set; }
}
