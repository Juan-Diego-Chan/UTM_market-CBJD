using UTMmarket.Core.Entities;
using UTMmarket.Core.Entities.Filters;

namespace UTMmarket.Core.Repositories;

/// <summary>
/// Contrato para el repositorio de Productos.
/// Define las operaciones de persistencia siguiendo Clean Architecture.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Recupera todos los productos mediante streaming asíncrono.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Flujo de productos.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Recupera un producto por su identificador único.
    /// </summary>
    /// <param name="id">Identificador del producto.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El producto encontrado o null.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca productos basados en criterios de filtrado.
    /// </summary>
    /// <param name="filter">Criterios de búsqueda.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Flujo de productos que coinciden con el filtro.</returns>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persiste un nuevo producto en el almacén de datos.
    /// </summary>
    /// <param name="product">Producto a crear.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El ID del nuevo producto.</returns>
    Task<int> AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza la información general de un producto existente.
    /// </summary>
    /// <param name="product">Producto con datos actualizados.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>True si la actualización fue exitosa.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualización atómica del stock de un producto.
    /// </summary>
    /// <param name="productId">ID del producto.</param>
    /// <param name="quantity">Nueva cantidad de stock.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>True si la actualización fue exitosa.</returns>
    Task<bool> UpdateStockAsync(int productId, int quantity, CancellationToken cancellationToken = default);
}
