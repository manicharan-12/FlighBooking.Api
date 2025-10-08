using FlightBooking.Api.Models;

namespace FlightBooking.Api.DTOs;

public record FlightCreateRequest(
    string FlightNumber,
    string Origin,
    string Destination,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    int Capacity
);

public record FlightUpdateRequest(
    string FlightNumber,
    string Origin,
    string Destination,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    int Capacity,
    FlightStatus Status
);
