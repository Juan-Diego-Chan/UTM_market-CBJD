using System.Data;
using Microsoft.Data.SqlClient;
using UTMmarket.Core.Entities;
using UTMmarket.Core.Entities.Filters;
using UTMmarket.Core.Repositories;
using UTMmarket.Infrastructure.Data;
using UTMmarket.Infrastructure.Mappers;
using UTMmarket.Infrastructure.Models.Data; // Importación explícita corregida

namespace UTMmarket.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de productos optimizada para Native AOT.
/// </summary>
public sealed class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    public async IAsyncEnumerable<Product> GetAllAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand("SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto", connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapToEntity(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand("SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE ProductoID = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapToEntity(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var query = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE 1=1";
        using var command = new SqlCommand { Connection = connection };

        if (!string.IsNullOrEmpty(filter.Name))
        {
            query += " AND Nombre LIKE @Name";
            command.Parameters.AddWithValue("@Name", $"%{filter.Name}%");
        }
        if (!string.IsNullOrEmpty(filter.SKU))
        {
            query += " AND SKU = @SKU";
            command.Parameters.AddWithValue("@SKU", filter.SKU);
        }

        command.CommandText = query;
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapToEntity(reader).ToDomain();
        }
    }

    public async Task<int> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var entity = product.ToEntity();
        using var command = new SqlCommand(@"
            INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock) 
            OUTPUT INSERTED.ProductoID
            VALUES (@Nombre, @SKU, @Marca, @Precio, @Stock)", connection);

        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var entity = product.ToEntity();
        using var command = new SqlCommand(@"
            UPDATE Producto SET Nombre = @Nombre, SKU = @SKU, Marca = @Marca, Precio = @Precio, Stock = @Stock
            WHERE ProductoID = @Id", connection);

        command.Parameters.AddWithValue("@Id", entity.ProductoId);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateStockAsync(int productId, int quantity, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand("UPDATE Producto SET Stock = @Stock WHERE ProductoID = @Id", connection);
        command.Parameters.AddWithValue("@Id", productId);
        command.Parameters.AddWithValue("@Stock", quantity);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private static ProductoEntity MapToEntity(SqlDataReader reader)
    {
        return new ProductoEntity(
            productoId: reader.GetInt32(0),
            nombre: reader.GetString(1),
            sku: reader.GetString(2)
        )
        {
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
