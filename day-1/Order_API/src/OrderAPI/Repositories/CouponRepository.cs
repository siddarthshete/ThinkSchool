using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using OrderApi.Interfaces;
using OrderApi.Models;

namespace OrderApi.Repositories;

public class CouponRepository : ICouponRepository
{
    private readonly OrderDbContext _db;

    public CouponRepository(OrderDbContext db)
    {
        _db = db;
    }

    public Task<Coupon?> GetActiveCouponByCodeAsync(string code, CancellationToken ct = default)
    {
        return _db.Coupons.FirstOrDefaultAsync(c => c.Code == code && c.IsActive, ct);
    }
}
