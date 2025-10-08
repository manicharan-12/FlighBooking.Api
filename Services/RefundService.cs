using FlightBooking.Api.Services.Interfaces;

namespace FlightBooking.Api.Services;

public class RefundService : IRefundService
{
    public Task<bool> RefundAsync(Guid bookingId, decimal amount)
    {
        // Integrate Stripe/PayPal/etc. here. For now assume success.
        return Task.FromResult(true);
    }
}
