using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using OrderApi.Interfaces;
using OrderApi.Models;

namespace OrderApi.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly OrderDbContext _db;

    public ProductRepository(OrderDbContext db)
    {
        _db = db;
    }

    public Task<List<Product>> GetProductsByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.ToList();
        return _db.Products.Where(p => idList.Contains(p.Id)).ToListAsync(ct);
    }

    public Task<bool> HasSufficientStockAsync(int productId, int quantity, CancellationToken ct = default)
    {
        return _db.Products
            .Where(p => p.Id == productId)
            .Select(p => p.StockQuantity >= quantity)
            .FirstOrDefaultAsync(ct);
    }

    public Task ReserveStockAsync(int productId, int quantity, CancellationToken ct = default)
    {
        var product = _db.Products.FirstOrDefault(p => p.Id == productId);
        if (product == null) return Task.CompletedTask;

        product.StockQuantity -= quantity;
        return Task.CompletedTask;
    }
}