using System.Data;
using Microsoft.Data.SqlClient;
using UTMmarket.Core.Entities;
using UTMmarket.Core.Entities.Filters;
using UTMmarket.Core.Repositories;
using UTMmarket.Infrastructure.Data;
using UTMmarket.Infrastructure.Mappers;
using UTMmarket.Infrastructure.Models.Data;

namespace UTMmarket.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de ventas optimizada para Native AOT.
/// Evita N+1 mediante lectura secuencial optimizada.
/// </summary>
public sealed class SaleRepositoryImpl(IDbConnectionFactory connectionFactory) : ISaleRepository
{
    public async IAsyncEnumerable<Sale> GetAllAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        // Estrategia: Leer IDs de ventas primero y luego hidratar (o leer todo en memoria si es pequeño, pero GetAllAsync sugiere streaming).
        // Para streaming real con hijos, lo ideal es ordenar por ID y leer join, pero complica el mapeo manual en streaming.
        // Aquí optaremos por un enfoque pragmático: Leer cabeceras y cargar detalles bajo demanda (N+1 controlado) O 
        // Mejor AOT approach: Usar MARS o leer todo si el dataset es manejable. 
        // Dadas las restricciones AOT y "Console App", haremos una lectura JOIN secuencial y agrupamiento manual.
        
        using var command = new SqlCommand(@"
            SELECT v.VentaID, v.Folio, v.FechaVenta, v.Estatus, v.TotalArticulos, v.TotalVenta,
                   d.DetalleID, d.ProductoID, d.PrecioUnitario, d.Cantidad, d.TotalDetalle
            FROM Venta v
            LEFT JOIN DetalleVenta d ON v.VentaID = d.VentaID
            ORDER BY v.VentaID", connection);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        VentaEntity? currentVenta = null;
        var currentDetalles = new List<DetalleVentaEntity>();

        while (await reader.ReadAsync(cancellationToken))
        {
            int ventaId = reader.GetInt32(0);

            if (currentVenta != null && currentVenta.VentaId != ventaId)
            {
                yield return currentVenta.ToDomain(currentDetalles);
                currentVenta = null;
                currentDetalles.Clear();
            }

            if (currentVenta == null)
            {
                currentVenta = MapHeader(reader);
            }

            if (!reader.IsDBNull(6)) // Si hay detalle (DetalleID no es null)
            {
                currentDetalles.Add(MapDetail(reader));
            }
        }

        if (currentVenta != null)
        {
            yield return currentVenta.ToDomain(currentDetalles);
        }
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand(@"
            SELECT v.VentaID, v.Folio, v.FechaVenta, v.Estatus, v.TotalArticulos, v.TotalVenta,
                   d.DetalleID, d.ProductoID, d.PrecioUnitario, d.Cantidad, d.TotalDetalle
            FROM Venta v
            LEFT JOIN DetalleVenta d ON v.VentaID = d.VentaID
            WHERE v.VentaID = @Id", connection);
        
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        VentaEntity? header = null;
        var details = new List<DetalleVentaEntity>();

        while (await reader.ReadAsync(cancellationToken))
        {
            if (header == null)
            {
                header = MapHeader(reader);
            }
            if (!reader.IsDBNull(6))
            {
                details.Add(MapDetail(reader));
            }
        }

        return header?.ToDomain(details);
    }

    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var sql = @"
            SELECT v.VentaID, v.Folio, v.FechaVenta, v.Estatus, v.TotalArticulos, v.TotalVenta,
                   d.DetalleID, d.ProductoID, d.PrecioUnitario, d.Cantidad, d.TotalDetalle
            FROM Venta v
            LEFT JOIN DetalleVenta d ON v.VentaID = d.VentaID
            WHERE 1=1";

        using var command = new SqlCommand();
        command.Connection = connection;

        if (filter.StartDate.HasValue)
        {
            sql += " AND v.FechaVenta >= @StartDate";
            command.Parameters.AddWithValue("@StartDate", filter.StartDate.Value);
        }
        if (filter.EndDate.HasValue)
        {
            sql += " AND v.FechaVenta <= @EndDate";
            command.Parameters.AddWithValue("@EndDate", filter.EndDate.Value);
        }
        if (!string.IsNullOrEmpty(filter.Folio))
        {
            sql += " AND v.Folio LIKE @Folio";
            command.Parameters.AddWithValue("@Folio", $"%{filter.Folio}%");
        }
        if (filter.MinTotalItems.HasValue)
        {
            sql += " AND v.TotalArticulos >= @MinTotal";
            command.Parameters.AddWithValue("@MinTotal", filter.MinTotalItems.Value);
        }

        sql += " ORDER BY v.VentaID";
        command.CommandText = sql;

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        VentaEntity? currentVenta = null;
        var currentDetalles = new List<DetalleVentaEntity>();

        while (await reader.ReadAsync(cancellationToken))
        {
            int ventaId = reader.GetInt32(0);

            if (currentVenta != null && currentVenta.VentaId != ventaId)
            {
                yield return currentVenta.ToDomain(currentDetalles);
                currentVenta = null;
                currentDetalles.Clear();
            }

            if (currentVenta == null)
            {
                currentVenta = MapHeader(reader);
            }

            if (!reader.IsDBNull(6))
            {
                currentDetalles.Add(MapDetail(reader));
            }
        }

        if (currentVenta != null)
        {
            yield return currentVenta.ToDomain(currentDetalles);
        }
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            var (header, details) = sale.ToEntity();

            // 1. Insertar Cabecera
            using var cmdHeader = new SqlCommand(@"
                INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                OUTPUT INSERTED.VentaID
                VALUES (@Folio, @Fecha, @TotalItems, @TotalVenta, @Estatus)", connection, transaction);
            
            cmdHeader.Parameters.AddWithValue("@Folio", header.Folio);
            cmdHeader.Parameters.AddWithValue("@Fecha", header.FechaVenta);
            cmdHeader.Parameters.AddWithValue("@TotalItems", header.TotalArticulos);
            cmdHeader.Parameters.AddWithValue("@TotalVenta", header.TotalVenta);
            cmdHeader.Parameters.AddWithValue("@Estatus", header.Estatus);

            var newIdObj = await cmdHeader.ExecuteScalarAsync(cancellationToken);
            int newId = (int)newIdObj!; // Seguro asumir no null si no falla

            // 2. Insertar Detalles
            foreach (var detail in details)
            {
                using var cmdDetail = new SqlCommand(@"
                    INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                    VALUES (@VentaID, @ProductoID, @Precio, @Cantidad, @Total)", connection, transaction);

                cmdDetail.Parameters.AddWithValue("@VentaID", newId);
                cmdDetail.Parameters.AddWithValue("@ProductoID", detail.ProductoId);
                cmdDetail.Parameters.AddWithValue("@Precio", detail.PrecioUnitario);
                cmdDetail.Parameters.AddWithValue("@Cantidad", detail.Cantidad);
                cmdDetail.Parameters.AddWithValue("@Total", detail.TotalDetalle);

                await cmdDetail.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            
            // Retornamos una nueva instancia con el ID generado, o mutamos la existente si el diseño lo permite.
            // Para inmutabilidad/records, mejor recrear. Sale es class con init, así que...
            // La entidad Sale original tiene ID 0. Devolvemos una copia con ID real.
            return await GetByIdAsync(newId, cancellationToken) ?? throw new InvalidOperationException("Error al recuperar la venta creada.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        
        // Asumimos que solo actualizamos el estatus o totales de la cabecera por simplicidad en este caso de uso,
        // ya que actualizar detalles implica lógica de borrado/inserción compleja.
        // Basado en prompt 12 "UpdateSaleStatus", el caso de uso es parcial.
        // Pero el repo es genérico. Implementaremos actualización de cabecera.
        
        var (header, _) = sale.ToEntity();

        using var command = new SqlCommand(@"
            UPDATE Venta 
            SET Estatus = @Estatus, TotalArticulos = @TotalItems, TotalVenta = @TotalVenta
            WHERE VentaID = @Id", connection);

        command.Parameters.AddWithValue("@Id", header.VentaId);
        command.Parameters.AddWithValue("@Estatus", header.Estatus);
        command.Parameters.AddWithValue("@TotalItems", header.TotalArticulos);
        command.Parameters.AddWithValue("@TotalVenta", header.TotalVenta);

        int rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    // Mappers manuales para DataReader
    private static VentaEntity MapHeader(SqlDataReader reader)
    {
        return new VentaEntity(
            ventaId: reader.GetInt32(0),
            folio: reader.GetString(1)
        )
        {
            FechaVenta = reader.GetDateTime(2),
            Estatus = reader.GetByte(3),
            TotalArticulos = reader.GetInt32(4),
            TotalVenta = reader.GetDecimal(5)
        };
    }

    private static DetalleVentaEntity MapDetail(SqlDataReader reader)
    {
        return new DetalleVentaEntity(
            detalleId: reader.GetInt32(6),
            ventaId: reader.GetInt32(0), // VentaID from join
            productoId: reader.GetInt32(7)
        )
        {
            PrecioUnitario = reader.GetDecimal(8),
            Cantidad = reader.GetInt32(9),
            TotalDetalle = reader.GetDecimal(10)
        };
    }
}
