using UTMmarket.Core.Entities;

namespace UTMmarket.Infrastructure.Models.Data;

public sealed class CustomerEntity(int customerId, string nombre, string email)
{
    public int CustomerId { get; init; } = customerId;
    public string Nombre { get; init; } = nombre;
    public string Email { get; init; } = email;
    public string? Telefono { get; init; }

    public Customer ToDomain() => new(CustomerId, Nombre, Email) { Telefono = Telefono };
    
    public static CustomerEntity FromDomain(Customer customer) => new(customer.CustomerID, customer.Nombre, customer.Email) { Telefono = customer.Telefono };
}
