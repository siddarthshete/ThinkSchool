using OrderApi.Models;

namespace OrderApi.Discounts;

public sealed class DiscountEngine
{
    private readonly IEnumerable<IDiscountRule> _rules;

    public DiscountEngine(IEnumerable<IDiscountRule> rules)
    {
        _rules = rules;
    }

    public async Task<decimal> CalculateAsync(decimal subtotal, Customer customer, string? couponCode, CancellationToken ct = default)
    {
        decimal total = 0;
        foreach (var rule in _rules)
        {
            total += await rule.CalculateAsync(subtotal, customer, couponCode, ct);
        }
        return total;
    }
}