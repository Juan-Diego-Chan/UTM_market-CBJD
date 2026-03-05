namespace UTMmarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla [Producto].
/// Optimizada para Native AOT y desvirtualización en .NET 10.
/// </summary>
public partial class ProductoEntity(int productoId, string nombre, string sku)
{
    public int ProductoId { get; init; } = productoId;
    public string Nombre { get; set; } = nombre;
    public string SKU { get; init; } = sku;
    public string? Marca { get; set; }

    public decimal Precio 
    { 
        get => field; 
        set => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(Precio), "El precio no puede ser negativo.") : value; 
    }

    public int Stock 
    { 
        get => field; 
        set => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(Stock), "El stock no puede ser negativo.") : value; 
    }
}
