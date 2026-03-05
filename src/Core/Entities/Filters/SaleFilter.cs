namespace UTMmarket.Core.Entities.Filters;

/// <summary>
/// Filtro inmutable para consultas de ventas.
/// </summary>
public sealed record SaleFilter(DateTime? StartDate = null, DateTime? EndDate = null, string? Folio = null, int? MinTotalItems = null);
