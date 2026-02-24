using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories; // SaleFilter is here

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for retrieving all sales.
/// </summary>
public interface IFetchAllSalesUseCase
{
    /// <summary>
    /// Executes the use case to retrieve an asynchronous stream of all sales.
    /// </summary>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An asynchronous enumerable collection of sales.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Defines the contract for retrieving a specific sale by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the use case to retrieve a sale by its ID.
    /// </summary>
    /// <param name="saleId">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the sale if found, otherwise null.</returns>
    Task<Sale?> ExecuteAsync(int saleId, CancellationToken cancellationToken);
}

/// <summary>
/// Defines the contract for retrieving sales based on specified filter criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes the use case to find sales based on a filter.
    /// </summary>
    /// <param name="filter">The filter criteria to apply for sale search.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An asynchronous enumerable collection of sales matching the filter.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken);
}

/// <summary>
/// Defines the contract for creating a new sale.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Executes the use case to create a new sale.
    /// </summary>
    /// <param name="sale">The sale domain entity to create.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the created sale (with assigned ID).</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken);
}

/// <summary>
/// Defines the contract for updating the status of an existing sale.
/// This is a specialized use case to handle partial updates efficiently.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Executes the use case to update the status of a sale.
    /// </summary>
    /// <param name="saleId">The unique identifier of the sale to update.</param>
    /// <param name="newStatus">The new status for the sale.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates if the status was updated.</returns>
    Task<bool> ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken cancellationToken);
}
