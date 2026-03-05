using UTMmarket.Core.Entities;
using UTMmarket.Infrastructure.Models.Data;

namespace UTMmarket.Infrastructure.Mappers;

/// <summary>
/// Mapeador de alto rendimiento para el Agregado de Venta.
/// Utiliza C# 14 Extension Members para un mapeo fluido y estático, optimizado para Native AOT.
/// </summary>
public static class SaleMapper
{
    #region Entity to Domain (ToDomain)

    /// <summary>
    /// Transforma una VentaEntity y sus detalles al modelo de dominio Sale.
    /// </summary>
    /// <param name="entity">Encabezado de la venta desde persistencia.</param>
    /// <param name="details">Lista de detalles asociados desde persistencia.</param>
    /// <returns>Objeto de dominio Sale con sus detalles cargados.</returns>
    public static Sale ToDomain(this VentaEntity entity, IEnumerable<DetalleVentaEntity> details)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(details);

        // Uso de constructor primario de Sale
        var sale = new Sale(entity.VentaId, entity.Folio)
        {
            SaleDate = entity.FechaVenta,
            Status = entity.Estatus.MapToStatus()
        };

        // Mapeo manual de detalles para evitar reflexión y asegurar compatibilidad AOT
        foreach (var detailEntity in details)
        {
            sale.Details.Add(detailEntity.ToDomain());
        }

        return sale;
    }

    /// <summary>
    /// Mapeo interno de DetalleVentaEntity a SaleDetail.
    /// </summary>
    private static SaleDetail ToDomain(this DetalleVentaEntity entity)
    {
        // SaleDetail requiere un Product. Creamos una representación mínima (shadow product)
        // con los datos disponibles en la tabla de detalles.
        var productStub = new Product(
            productId: entity.ProductoId,
            name: $"Producto ID: {entity.ProductoId}", // Placeholder: El nombre se resolvería con un Join
            sku: "N/A",
            price: entity.PrecioUnitario,
            stock: 0
        );

        return new SaleDetail(productStub, entity.Cantidad);
    }

    #endregion

    #region Domain to Entity (ToEntity)

    /// <summary>
    /// Transforma el objeto de dominio Sale a su representación de persistencia.
    /// </summary>
    /// <returns>Una tupla conteniendo el encabezado (VentaEntity) y sus detalles.</returns>
    public static (VentaEntity Header, List<DetalleVentaEntity> Details) ToEntity(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        var header = new VentaEntity(domain.SaleID, domain.Folio)
        {
            FechaVenta = domain.SaleDate,
            Estatus = domain.Status.MapToByte(),
            TotalArticulos = domain.TotalItems, // Propiedad calculada en Dominio
            TotalVenta = domain.TotalSale     // Propiedad calculada en Dominio
        };

        var detailsEntities = new List<DetalleVentaEntity>(domain.Details.Count);
        
        // Recorrido optimizado para .NET 10
        foreach (var d in domain.Details)
        {
            detailsEntities.Add(new DetalleVentaEntity(0, domain.SaleID, d.ProductID)
            {
                PrecioUnitario = d.UnitPrice,
                Cantidad = d.Quantity,
                TotalDetalle = d.TotalDetail
            });
        }

        return (header, detailsEntities);
    }

    #endregion

    #region Mapping Helpers

    /// <summary>
    /// Mapeo de byte de base de datos a Enum de Dominio.
    /// 1: Pendiente, 2: Completada, 3: Cancelada
    /// </summary>
    private static SaleStatus MapToStatus(this byte estatus) => estatus switch
    {
        1 => SaleStatus.Draft,
        2 => SaleStatus.Paid,
        3 => SaleStatus.Cancelled,
        _ => SaleStatus.Draft
    };

    /// <summary>
    /// Mapeo de Enum de Dominio a byte de base de datos.
    /// </summary>
    private static byte MapToByte(this SaleStatus status) => status switch
    {
        SaleStatus.Draft => 1,
        SaleStatus.Confirmed => 1,
        SaleStatus.Paid => 2,
        SaleStatus.Cancelled => 3,
        SaleStatus.Refunded => 3,
        _ => 1
    };

    #endregion
}
