namespace UTMmarket.Core.Entities;

/// <summary>
/// Detalle individual de una venta, preservando el precio histórico del producto.
/// </summary>
public sealed class SaleDetail(Product product, int quantity)
{
    public int ProductID { get; init; } = product.ProductID;
    public string ProductName { get; init; } = product.Name;
    
    // Capturamos el precio del producto al momento de crear el detalle para historial
    public decimal UnitPrice { get; init; } = product.Price;
    
    public int Quantity 
    { 
        get => field; 
        set => field = value <= 0 ? throw new ArgumentException("La cantidad debe ser mayor a cero.") : value; 
    } = quantity;

    // Miembro con cuerpo de expresión para cálculo dinámico
    public decimal TotalDetail => UnitPrice * Quantity;
}
