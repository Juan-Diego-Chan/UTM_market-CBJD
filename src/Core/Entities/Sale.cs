namespace UTMmarket.Core.Entities;

/// <summary>
/// Raíz de Agregación para la transacción comercial.
/// </summary>
public sealed class Sale(int saleId, string folio)
{
    public int SaleID { get; init; } = saleId;
    public string Folio { get; set; } = folio;
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Draft;
    
    // Colección de detalles de venta con inicialización por defecto
    public List<SaleDetail> Details { get; init; } = [];

    // Propiedades calculadas para sumar los detalles dinámicamente
    public int TotalItems => Details.Sum(d => d.Quantity);
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);
}
