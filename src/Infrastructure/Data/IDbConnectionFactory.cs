using System.Data;

namespace UTMmarket.Infrastructure.Data;

/// <summary>
/// Abstracción para la creación de conexiones a base de datos.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y retorna una nueva conexión a base de datos.
    /// </summary>
    IDbConnection CreateConnection();
}
