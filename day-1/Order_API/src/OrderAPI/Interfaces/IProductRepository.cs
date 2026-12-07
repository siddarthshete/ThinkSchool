using OrderApi.Models;

namespace OrderApi.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetProductsByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<bool> HasSufficientStockAsync(int productId, int quantity, CancellationToken ct = default);
    Task ReserveStockAsync(int productId, int quantity, CancellationToken ct = default);
}