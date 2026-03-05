using UTMmarket.Core.Entities;
using UTMmarket.Core.Entities.Filters;

namespace UTMmarket.Core.UseCases;

public interface IFetchAllProductsUseCase
{
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken = default);
}

public interface IFetchProductByIdUseCase
{
    Task<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IFetchProductsByFilterUseCase
{
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default);
}

public interface ICreateProductUseCase
{
    Task<int> ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}

public interface IUpdateProductUseCase
{
    Task<bool> ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}

public interface IUpdateProductStockUseCase
{
    Task<bool> ExecuteAsync(int productId, int quantity, CancellationToken cancellationToken = default);
}
