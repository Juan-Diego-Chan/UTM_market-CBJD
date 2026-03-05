using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace UTMmarket.Infrastructure.Data;

/// <summary>
/// Implementación concreta de la factoría de conexiones para SQL Server.
/// </summary>
public sealed class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection") 
        ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");

    public IDbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
