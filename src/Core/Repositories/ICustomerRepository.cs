using UTMmarket.Core.Entities;

namespace UTMmarket.Core.Repositories;

public interface ICustomerRepository
{
    IAsyncEnumerable<Customer> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default);
}
