namespace UTMmarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla [Venta].
/// </summary>
public partial class VentaEntity(int ventaId, string folio)
{
    public int VentaId { get; init; } = ventaId;
    public string Folio { get; init; } = folio;
    public DateTime FechaVenta { get; set; } = DateTime.Now;
    public byte Estatus { get; set; } // 1: Pendiente, 2: Completada, 3: Cancelada

    public int TotalArticulos 
    { 
        get => field; 
        set => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(TotalArticulos), "El total de artículos no puede ser negativo.") : value; 
    }

    public decimal TotalVenta 
    { 
        get => field; 
        set => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(TotalVenta), "El total de venta no puede ser negativo.") : value; 
    }
}
