namespace UTMmarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla [DetalleVenta].
/// </summary>
public partial class DetalleVentaEntity(int detalleId, int ventaId, int productoId)
{
    public int DetalleId { get; init; } = detalleId;
    public int VentaId { get; init; } = ventaId;
    public int ProductoId { get; init; } = productoId;

    public decimal PrecioUnitario 
    { 
        get => field; 
        set => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(PrecioUnitario), "El precio unitario no puede ser negativo.") : value; 
    }

    public int Cantidad 
    { 
        get => field; 
        set => field = value <= 0 ? throw new ArgumentOutOfRangeException(nameof(Cantidad), "La cantidad debe ser mayor a cero.") : value; 
    }

    public decimal TotalDetalle 
    { 
        get => field; 
        set => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(TotalDetalle), "El total del detalle no puede ser negativo.") : value; 
    }
}
