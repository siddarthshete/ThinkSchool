using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using OrderApi.Interfaces;
using OrderApi.Models;

namespace OrderApi.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _db;

    public OrderRepository(OrderDbContext db)
    {
        _db = db;
    }

    public Task<Order?> GetOrderByIdAsync(int id, CancellationToken ct = default)
    {
        return _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public Task AddOrderAsync(Order order, CancellationToken ct = default)
    {
        _db.Orders.Add(order);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }
}