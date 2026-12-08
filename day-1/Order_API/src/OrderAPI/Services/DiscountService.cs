using OrderApi.Discounts;
using OrderApi.Interfaces;
using OrderApi.Models;

namespace OrderApi.Services;

public class DiscountService : IDiscountService
{
    private readonly DiscountEngine _engine;

    public DiscountService(DiscountEngine engine)
    {
        _engine = engine;
    }

    public Task<decimal> CalculateDiscountAsync(decimal subtotal, Customer customer, string? couponCode, CancellationToken ct = default)
        => _engine.CalculateAsync(subtotal, customer, couponCode, ct);
}