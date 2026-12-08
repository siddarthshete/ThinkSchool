using OrderApi.Interfaces;
using OrderApi.Models;

namespace OrderApi.Discounts;

public sealed class CouponDiscountRule : IDiscountRule
{
    private readonly ICouponRepository _couponRepository;

    public CouponDiscountRule(ICouponRepository couponRepository)
    {
        _couponRepository = couponRepository;
    }

    public async Task<decimal> CalculateAsync(decimal subtotal, Customer customer, string? couponCode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(couponCode)) return 0m;

        var coupon = await _couponRepository.GetActiveCouponByCodeAsync(couponCode, ct);
        if (coupon is null) return 0m;

        return subtotal * (coupon.DiscountPercentage / 100m);
    }
}