using OrderApi.Models;

namespace OrderApi.Interfaces;

public interface ICouponRepository
{
    Task<Coupon?> GetActiveCouponByCodeAsync(string code, CancellationToken ct = default);
}