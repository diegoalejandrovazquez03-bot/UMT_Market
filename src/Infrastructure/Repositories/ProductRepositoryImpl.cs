using System.Data;
using System.Text;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Mappers;
using UTM_Market.Infrastructure.Models.Data;
using UTM_Market.Infrastructure.Persistence;

namespace UTM_Market.Infrastructure.Repositories;

/// <summary>
/// Concrete implementation of the product repository, optimized for Native AOT.
/// This class uses raw ADO.NET (Microsoft.Data.SqlClient) and manual mapping
/// to ensure full compatibility with AOT compilation, avoiding reflection-based ORMs.
/// </summary>
public class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM dbo.Producto;";
        await using var command = new SqlCommand(sql, (SqlConnection)connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        
        while (await reader.ReadAsync(cancellationToken))
        {
            var entity = MapToEntity(reader);
            yield return entity.ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken)
    {
        await using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM dbo.Producto WHERE ProductoID = @ProductoID;";
        await using var command = new SqlCommand(sql, (SqlConnection)connection);
        command.Parameters.AddWithValue("@ProductoID", productId);

        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        
        if (await reader.ReadAsync(cancellationToken))
        {
            var entity = MapToEntity(reader);
            return entity.ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        var (sql, parameters) = BuildFilterQuery(filter);
        await using var command = new SqlCommand(sql, (SqlConnection)connection);
        command.Parameters.AddRange(parameters.ToArray());

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            var entity = MapToEntity(reader);
            yield return entity.ToDomain();
        }
    }
    
    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken)
    {
        await using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        const string sql = @"
            INSERT INTO dbo.Producto (Nombre, SKU, Marca, Precio, Stock)
            OUTPUT INSERTED.ProductoID
            VALUES (@Nombre, @SKU, @Marca, @Precio, @Stock);";
        
        await using var command = new SqlCommand(sql, (SqlConnection)connection);
        var entity = product.ToEntity();
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        var newId = (int)await command.ExecuteScalarAsync(cancellationToken);
        
        // Return the domain entity with the new ID
        return new Product(newId, product.Name, product.SKU, product.Brand)
        {
            Price = product.Price,
            Stock = product.Stock
        };
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken)
    {
        await using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        const string sql = @"
            UPDATE dbo.Producto SET
                Nombre = @Nombre,
                SKU = @SKU,
                Marca = @Marca,
                Precio = @Precio,
                Stock = @Stock
            WHERE ProductoID = @ProductoID;";

        await using var command = new SqlCommand(sql, (SqlConnection)connection);
        var entity = product.ToEntity();
        command.Parameters.AddWithValue("@ProductoID", entity.ProductoID);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateStockAsync(int productId, int newStock, CancellationToken cancellationToken)
    {
        await using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        const string sql = "UPDATE dbo.Producto SET Stock = @Stock WHERE ProductoID = @ProductoID;";
        await using var command = new SqlCommand(sql, (SqlConnection)connection);
        command.Parameters.AddWithValue("@Stock", newStock);
        command.Parameters.AddWithValue("@ProductoID", productId);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    /// <summary>
    /// Manually maps a SqlDataReader record to a ProductoEntity.
    /// This helper method is central to the AOT-compatible design.
    /// </summary>
    private static ProductoEntity MapToEntity(SqlDataReader reader)
    {
        var entity = new ProductoEntity(
            ProductoID: reader.GetInt32(reader.GetOrdinal("ProductoID")),
            Nombre: reader.GetString(reader.GetOrdinal("Nombre")),
            SKU: reader.GetString(reader.GetOrdinal("SKU")),
            Marca: reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString(reader.GetOrdinal("Marca"))
        )
        {
            Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
            Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
        };
        return entity;
    }

    /// <summary>
    /// Builds a dynamic but safe SQL query from the ProductFilter.
    /// All values are parameterized to prevent SQL injection.
    /// </summary>
    private static (string, List<SqlParameter>) BuildFilterQuery(ProductFilter filter)
    {
        var query = new StringBuilder("SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM dbo.Producto WHERE 1=1");
        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            query.Append(" AND Nombre LIKE @Name");
            parameters.Add(new SqlParameter("@Name", $"%{filter.Name}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            query.Append(" AND SKU = @SKU");
            parameters.Add(new SqlParameter("@SKU", filter.SKU));
        }
        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            query.Append(" AND Marca LIKE @Brand");
            parameters.Add(new SqlParameter("@Brand", $"%{filter.Brand}%"));
        }
        if (filter.MinPrice.HasValue)
        {
            query.Append(" AND Precio >= @MinPrice");
            parameters.Add(new SqlParameter("@MinPrice", filter.MinPrice.Value));
        }
        if (filter.MaxPrice.HasValue)
        {
            query.Append(" AND Precio <= @MaxPrice");
            parameters.Add(new SqlParameter("@MaxPrice", filter.MaxPrice.Value));
        }
        if (filter.MinStock.HasValue)
        {
            query.Append(" AND Stock >= @MinStock");
            parameters.Add(new SqlParameter("@MinStock", filter.MinStock.Value));
        }
        if (filter.MaxStock.HasValue)
        {
            query.Append(" AND Stock <= @MaxStock");
            parameters.Add(new SqlParameter("@MaxStock", filter.MaxStock.Value));
        }

        return (query.ToString(), parameters);
    }
}
