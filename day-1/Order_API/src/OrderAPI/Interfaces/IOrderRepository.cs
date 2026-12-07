using OrderApi.Models;

namespace OrderApi.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetOrderByIdAsync(int id, CancellationToken ct = default);
    Task AddOrderAsync(Order order, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}