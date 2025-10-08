namespace FlightBooking.Api.Services.Interfaces;

public interface IRefundService
{
    Task<bool> RefundAsync(Guid bookingId, decimal amount);
}
