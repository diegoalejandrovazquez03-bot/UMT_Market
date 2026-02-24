using System.Data;

namespace UTM_Market.Infrastructure.Persistence;

/// <summary>
/// Contrato para la creación de conexiones a la base de datos SQL.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y abre una nueva instancia de <see cref="IDbConnection"/>.
    /// </summary>
    /// <returns>Una conexión abierta.</returns>
    Task<IDbConnection> CreateConnectionAsync();
}
