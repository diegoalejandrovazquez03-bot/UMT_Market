using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UTM_Market.Infrastructure.Persistence;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Repositories;

namespace UTM_Market.Infrastructure;

/// <summary>
/// Extensiones para la configuración de servicios de infraestructura.
/// </summary>
public static class PersistenceServiceExtensions
{
    /// <summary>
    /// Registra la infraestructura de persistencia basada en Dapper.
    /// </summary>
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no se encuentra configurada.");

        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory 
        { 
            ConnectionString = connectionString 
        });

        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();

        return services;
    }
}
