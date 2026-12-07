using OrderApi.Interfaces;
using OrderApi.Models;

namespace OrderApi.Services;

public class DiscountService : IDiscountService
{
    private readonly ICouponRepository _couponRepository;

    public DiscountService(ICouponRepository couponRepository)
    {
        _couponRepository = couponRepository;
    }

    public async Task<decimal> CalculateDiscountAsync(
        decimal subtotal,
        Customer customer,
        string? couponCode,
        CancellationToken ct = default)
    {
        decimal discount = 0;

        if (customer.IsVip)
        {
            discount += subtotal * 0.10m;
        }

        if (!string.IsNullOrWhiteSpace(couponCode))
        {
            var coupon = await _couponRepository.GetActiveCouponByCodeAsync(couponCode, ct);
            if (coupon != null)
            {
                discount += subtotal * (coupon.DiscountPercentage / 100m);
            }
        }

        if (subtotal > 500)
        {
            discount += 25;
        }

        return discount;
    }
}