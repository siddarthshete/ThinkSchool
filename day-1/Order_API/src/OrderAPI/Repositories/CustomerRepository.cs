using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using OrderApi.Interfaces;
using OrderApi.Models;

namespace OrderApi.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly OrderDbContext _db;

    public CustomerRepository(OrderDbContext db)
    {
        _db = db;
    }

    public Task<Customer?> GetCustomerByIdAsync(int id, CancellationToken ct = default)
    {
        return _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
    }
}