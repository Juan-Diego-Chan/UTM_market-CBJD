using UTMmarket.Core.Entities;
using UTMmarket.Core.Entities.Filters;

namespace UTMmarket.Core.Repositories;

/// <summary>
/// Contrato para el repositorio de Ventas (Agregado Raíz).
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Recupera todas las ventas mediante streaming.
    /// </summary>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Recupera una venta y sus detalles por ID.
    /// </summary>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca ventas que coincidan con el filtro proporcionado.
    /// </summary>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persiste una nueva venta y sus detalles transaccionalmente.
    /// </summary>
    /// <returns>La venta persistida con su ID generado.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza una venta existente.
    /// </summary>
    Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default);
}
