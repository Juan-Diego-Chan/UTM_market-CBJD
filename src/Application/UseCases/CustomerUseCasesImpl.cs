using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application.UseCases;

public sealed class FetchAllCustomersUseCaseImpl(ICustomerRepository repository) : IFetchAllCustomersUseCase
{
    public IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken cancellationToken = default)
        => repository.GetAllAsync(cancellationToken);
}

public sealed class CreateCustomerUseCaseImpl(ICustomerRepository repository) : ICreateCustomerUseCase
{
    public Task<Customer> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default)
        => repository.AddAsync(customer, cancellationToken);
}
