using Microsoft.Data.SqlClient;
using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Infrastructure.Data;
using UTMmarket.Infrastructure.Models.Data;

namespace UTMmarket.Infrastructure.Repositories;

public sealed class CustomerRepositoryImpl(IDbConnectionFactory connectionFactory) : ICustomerRepository
{
    public async IAsyncEnumerable<Customer> GetAllAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand("SELECT ClienteID, Nombre, Email, Telefono FROM dbo.Cliente", connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new CustomerEntity(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2)
            ) { Telefono = reader.IsDBNull(3) ? null : reader.GetString(3) }.ToDomain();
        }
    }

    public async Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand("SELECT ClienteID, Nombre, Email, Telefono FROM dbo.Cliente WHERE ClienteID = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            return new CustomerEntity(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2)
            ) { Telefono = reader.IsDBNull(3) ? null : reader.GetString(3) }.ToDomain();
        }

        return null;
    }

    public async Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand(@"
            INSERT INTO dbo.Cliente (Nombre, Email, Telefono)
            OUTPUT INSERTED.ClienteID
            VALUES (@Nombre, @Email, @Telefono)", connection);
        
        command.Parameters.AddWithValue("@Nombre", customer.Nombre);
        command.Parameters.AddWithValue("@Email", customer.Email);
        command.Parameters.AddWithValue("@Telefono", (object?)customer.Telefono ?? DBNull.Value);

        var newId = (int)await command.ExecuteScalarAsync(cancellationToken)!;
        return customer with { CustomerID = newId };
    }
}
