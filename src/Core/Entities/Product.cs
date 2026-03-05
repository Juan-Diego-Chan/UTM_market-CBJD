namespace UTMmarket.Core.Entities;

/// <summary>
/// Entidad pura de Producto optimizada para .NET 10.
/// </summary>
public sealed class Product(int productId, string name, string sku, decimal price, int stock)
{
    public int ProductID { get; init; } = productId;
    public string Name { get; set; } = name;
    public string SKU { get; set; } = sku;
    public string Brand { get; set; } = string.Empty;

    // C# 14: Validación directa en el accessor sin declarar campo privado manual
    public decimal Price 
    { 
        get => field; 
        set => field = value < 0 ? throw new ArgumentException("El precio no puede ser negativo.") : value; 
    } = price;

    public int Stock 
    { 
        get => field; 
        set => field = value < 0 ? throw new ArgumentException("El stock no puede ser negativo.") : value; 
    } = stock;
}
