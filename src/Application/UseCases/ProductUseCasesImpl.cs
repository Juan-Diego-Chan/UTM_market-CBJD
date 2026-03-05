using UTMmarket.Core.Entities;
using UTMmarket.Core.Entities.Filters;
using UTMmarket.Core.Repositories;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application.UseCases;

public sealed class FetchAllProductsUseCaseImpl(IProductRepository repository) : IFetchAllProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken = default) 
        => repository.GetAllAsync(cancellationToken);
}

public sealed class FetchProductByIdUseCaseImpl(IProductRepository repository) : IFetchProductByIdUseCase
{
    public Task<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default) 
        => repository.GetByIdAsync(id, cancellationToken);
}

public sealed class FetchProductsByFilterUseCaseImpl(IProductRepository repository) : IFetchProductsByFilterUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default) 
        => repository.FindAsync(filter, cancellationToken);
}

public sealed class CreateProductUseCaseImpl(IProductRepository repository) : ICreateProductUseCase
{
    public Task<int> ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        // Validación básica de negocio
        if (product.Price < 0) throw new ArgumentException("El precio no puede ser negativo.");
        if (product.Stock < 0) throw new ArgumentException("El stock no puede ser negativo.");
        
        return repository.AddAsync(product, cancellationToken);
    }
}

public sealed class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public Task<bool> ExecuteAsync(Product product, CancellationToken cancellationToken = default) 
        => repository.UpdateAsync(product, cancellationToken);
}

public sealed class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public Task<bool> ExecuteAsync(int productId, int quantity, CancellationToken cancellationToken = default)
    {
        if (quantity < 0) throw new ArgumentException("El stock no puede ser negativo.");
        return repository.UpdateStockAsync(productId, quantity, cancellationToken);
    }
}
