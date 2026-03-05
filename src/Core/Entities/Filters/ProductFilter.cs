namespace UTMmarket.Core.Entities.Filters;

/// <summary>
/// Objeto de filtro para consultas de productos, optimizado para interceptores AOT.
/// </summary>
public sealed record ProductFilter(string? Name = null, string? SKU = null, decimal? MinPrice = null, decimal? MaxPrice = null, bool? InStockOnly = null);
