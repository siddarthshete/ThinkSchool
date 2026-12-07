using OrderApi.Models;

namespace OrderApi.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetCustomerByIdAsync(int id, CancellationToken ct = default);
}