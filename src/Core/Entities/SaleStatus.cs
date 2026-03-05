namespace UTMmarket.Core.Entities;

/// <summary>
/// Estatus del ciclo de vida de una venta.
/// </summary>
public enum SaleStatus
{
    Draft,
    Confirmed,
    Paid,
    Cancelled,
    Refunded
}
