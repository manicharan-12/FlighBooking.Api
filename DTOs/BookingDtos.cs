namespace FlightBooking.Api.DTOs;

public record CreateBookingRequest(Guid FlightId, string PassengerName, string PassengerEmail);
public record BookingResponse(Guid Id, Guid FlightId, string FlightNumber, DateTime DepartureTime, string PassengerName, string PassengerEmail, string Status, string PaymentStatus);
