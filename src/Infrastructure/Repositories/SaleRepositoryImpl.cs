using System.Data;
using Microsoft.Data.SqlClient;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Mappers;
using UTM_Market.Infrastructure.Models.Data;
using UTM_Market.Infrastructure.Persistence;
using System.Runtime.CompilerServices;

namespace UTM_Market.Infrastructure.Repositories;

/// <summary>
/// AOT-compatible implementation of the sales repository.
/// Handles hierarchical data (sales and details) efficiently by avoiding N+1 queries.
/// </summary>
public class SaleRepositoryImpl(IDbConnectionFactory connectionFactory, IProductRepository productRepository) : ISaleRepository
{
    private const string SaleQuery = @"
        SELECT 
            v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
            dv.DetalleVentaID, dv.ProductoID, dv.Cantidad, dv.PrecioUnitario, dv.TotalDetalle
        FROM dbo.Venta v
        LEFT JOIN dbo.DetalleVenta dv ON v.VentaID = dv.VentaID";

    public async Task<Sale?> GetByIdAsync(int saleId, CancellationToken cancellationToken)
    {
        var allProducts = await GetProductsMap(cancellationToken);
        
        await using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        var sql = $"{SaleQuery} WHERE v.VentaID = @VentaID;";
        await using var command = new SqlCommand(sql, (SqlConnection)connection);
        command.Parameters.AddWithValue("@VentaID", saleId);
        
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        VentaEntity? ventaEntity = null;
        while (await reader.ReadAsync(cancellationToken))
        {
            if (ventaEntity == null)
            {
                ventaEntity = MapToVentaEntity(reader);
            }
            if (!reader.IsDBNull(reader.GetOrdinal("DetalleVentaID")))
            {
                ventaEntity.Detalles.Add(MapToDetalleVentaEntity(reader));
            }
        }

        return ventaEntity?.ToDomain(ventaEntity.Detalles, allProducts);
    }
    
    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var allProducts = await GetProductsMap(cancellationToken);

        await using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        var sql = $"{SaleQuery} ORDER BY v.VentaID;";
        await using var command = new SqlCommand(sql, (SqlConnection)connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        VentaEntity? currentVenta = null;
        while (await reader.ReadAsync(cancellationToken))
        {
            int ventaId = reader.GetInt32(reader.GetOrdinal("VentaID"));
            if (currentVenta == null || currentVenta.VentaID != ventaId)
            {
                if (currentVenta != null)
                {
                    yield return currentVenta.ToDomain(currentVenta.Detalles, allProducts);
                }
                currentVenta = MapToVentaEntity(reader);
            }

            if (!reader.IsDBNull(reader.GetOrdinal("DetalleVentaID")))
            {
                currentVenta.Detalles.Add(MapToDetalleVentaEntity(reader));
            }
        }
        
        if (currentVenta != null)
        {
            yield return currentVenta.ToDomain(currentVenta.Detalles, allProducts);
        }
    }
    
    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken)
    {
        await using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var ventaEntity = sale.ToEntity();
            const string ventaSql = @"
                INSERT INTO dbo.Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                OUTPUT INSERTED.VentaID
                VALUES (@Folio, @FechaVenta, @TotalArticulos, @TotalVenta, @Estatus);";
            
            await using var ventaCmd = new SqlCommand(ventaSql, (SqlConnection)connection, transaction);
            ventaCmd.Parameters.AddWithValue("@Folio", ventaEntity.Folio);
            ventaCmd.Parameters.AddWithValue("@FechaVenta", ventaEntity.FechaVenta);
            ventaCmd.Parameters.AddWithValue("@TotalArticulos", ventaEntity.TotalArticulos);
            ventaCmd.Parameters.AddWithValue("@TotalVenta", ventaEntity.TotalVenta);
            ventaCmd.Parameters.AddWithValue("@Estatus", ventaEntity.Estatus);

            var newSaleId = (int)await ventaCmd.ExecuteScalarAsync(cancellationToken);

            const string detalleSql = @"
                INSERT INTO dbo.DetalleVenta (VentaID, ProductoID, Cantidad, PrecioUnitario, TotalDetalle)
                VALUES (@VentaID, @ProductoID, @Cantidad, @PrecioUnitario, @TotalDetalle);";

            foreach (var detail in sale.Details)
            {
                var detalleEntity = detail.ToEntity(newSaleId);
                await using var detalleCmd = new SqlCommand(detalleSql, (SqlConnection)connection, transaction);
                detalleCmd.Parameters.AddWithValue("@VentaID", newSaleId);
                detalleCmd.Parameters.AddWithValue("@ProductoID", detalleEntity.ProductoID);
                detalleCmd.Parameters.AddWithValue("@Cantidad", detalleEntity.Cantidad);
                detalleCmd.Parameters.AddWithValue("@PrecioUnitario", detalleEntity.PrecioUnitario);
                detalleCmd.Parameters.AddWithValue("@TotalDetalle", detalleEntity.TotalDetalle);
                await detalleCmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);

            return new Sale(newSaleId, sale.Folio, sale.SaleDate)
            {
                Status = sale.Status
            };
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<Dictionary<int, Product>> GetProductsMap(CancellationToken cancellationToken)
    {
        var products = new Dictionary<int, Product>();
        await foreach (var product in productRepository.GetAllAsync(cancellationToken))
        {
            products[product.ProductID] = product;
        }
        return products;
    }
    
    private static VentaEntity MapToVentaEntity(SqlDataReader reader) => new(
        VentaID: reader.GetInt32(reader.GetOrdinal("VentaID")),
        Folio: reader.GetString(reader.GetOrdinal("Folio")),
        FechaVenta: reader.GetDateTime(reader.GetOrdinal("FechaVenta"))
    )
    {
        TotalArticulos = reader.GetInt32(reader.GetOrdinal("TotalArticulos")),
        TotalVenta = reader.GetDecimal(reader.GetOrdinal("TotalVenta")),
        Estatus = reader.GetByte(reader.GetOrdinal("Estatus"))
    };

    private static DetalleVentaEntity MapToDetalleVentaEntity(SqlDataReader reader) => new(
        reader.GetInt32(reader.GetOrdinal("DetalleVentaID")),
        reader.GetInt32(reader.GetOrdinal("VentaID")),
        reader.GetInt32(reader.GetOrdinal("ProductoID"))
    )
    {
        Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad")),
        PrecioUnitario = reader.GetDecimal(reader.GetOrdinal("PrecioUnitario")),
        TotalDetalle = reader.GetDecimal(reader.GetOrdinal("TotalDetalle"))
    };
}
