using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

public interface IFetchAllCustomersUseCase
{
    IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken cancellationToken = default);
}

public interface ICreateCustomerUseCase
{
    Task<Customer> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default);
}
