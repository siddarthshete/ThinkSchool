using OrderApi.Models;

namespace OrderApi.Discounts;

public sealed class BulkOrderDiscountRule : IDiscountRule
{
    public Task<decimal> CalculateAsync(decimal subtotal, Customer customer, string? couponCode, CancellationToken ct = default)
        => Task.FromResult(subtotal > 500 ? 25m : 0m);
}