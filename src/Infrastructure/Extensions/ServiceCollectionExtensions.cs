using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UTMmarket.Core.Repositories;
using UTMmarket.Infrastructure.Data;
using UTMmarket.Infrastructure.Repositories;

namespace UTMmarket.Infrastructure.Extensions;

/// <summary>
/// Métodos de extensión para registrar servicios de infraestructura.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra la persistencia y los repositorios.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Registrar Factoría de Conexión
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

        // Registrar Repositorios (Scope Manual será manejado en Program.cs o capas superiores)
        // Se registran como Scoped o Transient dependiendo del uso de la conexión.
        // Dado que la Factory crea una nueva conexión cada vez, Transient es seguro.
        services.AddTransient<IProductRepository, ProductRepositoryImpl>();
        services.AddTransient<ISaleRepository, SaleRepositoryImpl>();
        services.AddTransient<ICustomerRepository, CustomerRepositoryImpl>();

        return services;
    }
}
