using UTMmarket.Core.Entities;
using UTMmarket.Core.Entities.Filters;
using UTMmarket.Core.Repositories;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application.UseCases;

public sealed class FetchAllSalesUseCaseImpl(ISaleRepository repository) : IFetchAllSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default) 
        => repository.GetAllAsync(cancellationToken);
}

public sealed class FetchSaleByIdUseCaseImpl(ISaleRepository repository) : IFetchSaleByIdUseCase
{
    public Task<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default) 
        => repository.GetByIdAsync(id, cancellationToken);
}

public sealed class FetchSalesByFilterUseCaseImpl(ISaleRepository repository) : IFetchSalesByFilterUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default) 
        => repository.FindAsync(filter, cancellationToken);
}

public sealed class CreateSaleUseCaseImpl(ISaleRepository repository, IProductRepository productRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        if (sale.Details.Count == 0)
            throw new ArgumentException("La venta debe tener al menos un detalle.");

        // Validar stock y existencia de productos (Lógica de Dominio compleja)
        foreach (var detail in sale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.ProductID, cancellationToken);
            if (product == null)
                throw new InvalidOperationException($"El producto {detail.ProductID} no existe.");
            
            if (product.Stock < detail.Quantity)
                throw new InvalidOperationException($"Stock insuficiente para el producto {product.Name}. Disponible: {product.Stock}");

            // Decrementar stock (en una transacción real esto debería ser parte de la misma unidad de trabajo)
            // Aquí asumimos consistencia eventual o manejo por BD. 
            // Idealmente el repositorio de venta manejaría todo o un servicio de dominio.
            // Por simplicidad y mandato de separar repos, actualizamos stock aquí.
            await productRepository.UpdateStockAsync(product.ProductID, product.Stock - detail.Quantity, cancellationToken);
        }

        sale.Status = SaleStatus.Paid; // Por defecto pagada al crear en este MVP
        return await repository.AddAsync(sale, cancellationToken);
    }
}

public sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task<bool> ExecuteAsync(int saleId, SaleStatus status, CancellationToken cancellationToken = default)
    {
        var sale = await repository.GetByIdAsync(saleId, cancellationToken);
        if (sale == null) return false;

        sale.Status = status;
        return await repository.UpdateAsync(sale, cancellationToken);
    }
}
