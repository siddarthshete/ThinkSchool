using OrderApi.Interfaces;

namespace OrderApi.Services;

public class PaymentProcessor : IPaymentProcessor
{
    public Task<bool> ProcessPaymentAsync(string method, decimal amount, CancellationToken ct = default)
    {
        // Dummy payment simulator
        if (amount > 10000) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}