using OrderApi.Models;

namespace OrderApi.Discounts;

public interface IDiscountRule
{
    Task<decimal> CalculateAsync(decimal subtotal, Customer customer, string? couponCode, CancellationToken ct = default);
}