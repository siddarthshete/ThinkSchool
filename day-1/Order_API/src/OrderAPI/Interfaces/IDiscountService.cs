using OrderApi.Models;

namespace OrderApi.Interfaces;

public interface IDiscountService
{
    Task<decimal> CalculateDiscountAsync(
        decimal subtotal,
        Customer customer,
        string? couponCode,
        CancellationToken ct = default);
}