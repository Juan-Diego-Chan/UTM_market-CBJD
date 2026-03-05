using UTMmarket.Core.Entities;
using UTMmarket.Core.Entities.Filters;

namespace UTMmarket.Core.UseCases;

public interface IFetchAllSalesUseCase
{
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default);
}

public interface IFetchSaleByIdUseCase
{
    Task<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IFetchSalesByFilterUseCase
{
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}

public interface ICreateSaleUseCase
{
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default);
}

public interface IUpdateSaleStatusUseCase
{
    Task<bool> ExecuteAsync(int saleId, SaleStatus status, CancellationToken cancellationToken = default);
}
