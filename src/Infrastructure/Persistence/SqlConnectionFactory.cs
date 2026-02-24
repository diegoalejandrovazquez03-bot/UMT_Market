using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace UTM_Market.Infrastructure.Persistence;

/// <summary>
/// Implementación de la factoría de conexiones utilizando Microsoft.Data.SqlClient.
/// </summary>
public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    public required string ConnectionString 
    { 
        get; 
        init 
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(value));
                
            field = value; 
        }
    }

    public async Task<IDbConnection> CreateConnectionAsync()
    {
        var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }
}
