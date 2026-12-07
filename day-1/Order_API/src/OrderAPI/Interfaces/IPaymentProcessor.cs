namespace OrderApi.Interfaces;

public interface IPaymentProcessor
{
    Task<bool> ProcessPaymentAsync(string method, decimal amount, CancellationToken ct = default);
}