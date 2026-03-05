using UTMmarket.Core.Entities;
using UTMmarket.Infrastructure.Models.Data;

namespace UTMmarket.Infrastructure.Mappers;

/// <summary>
/// Mapeador estático de alto rendimiento para la entidad Producto.
/// Diseñado para ser compatible con Native AOT y Trimming en .NET 10.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Convierte una entidad de infraestructura (Persistencia) a una entidad de dominio (Negocio).
    /// </summary>
    /// <param name="entity">Entidad de base de datos ProductoEntity.</param>
    /// <returns>Objeto de dominio Product.</returns>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        // Mapeo manual directo para evitar reflexión
        return new Product(
            productId: entity.ProductoId,
            name: entity.Nombre,
            sku: entity.SKU,
            price: entity.Precio,
            stock: entity.Stock
        )
        {
            Brand = entity.Marca ?? string.Empty
        };
    }

    /// <summary>
    /// Convierte una entidad de dominio (Negocio) a una entidad de infraestructura (Persistencia).
    /// </summary>
    /// <param name="domain">Objeto de dominio Product.</param>
    /// <returns>Entidad de base de datos ProductoEntity.</returns>
    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        // Mapeo manual directo con correspondencia de nombres de base de datos
        return new ProductoEntity(
            productoId: domain.ProductID,
            nombre: domain.Name,
            sku: domain.SKU
        )
        {
            Marca = domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };
    }
}
