using OrderApi.Models;

namespace OrderApi.Discounts;

public sealed class VipDiscountRule : IDiscountRule
{
    public Task<decimal> CalculateAsync(decimal subtotal, Customer customer, string? couponCode, CancellationToken ct = default)
        => Task.FromResult(customer.IsVip ? subtotal * 0.10m : 0m);
}