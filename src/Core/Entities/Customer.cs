namespace UTMmarket.Core.Entities;

public sealed record Customer(int CustomerID, string Nombre, string Email)
{
    public string? Telefono { get; init; }
}
