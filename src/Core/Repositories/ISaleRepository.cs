using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Defines the contract for sale data access operations.
/// It works exclusively with domain entities and abstracts persistence details.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves a single sale by its unique identifier, including all its details.
    /// </summary>
    /// <param name="saleId">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the sale if found, otherwise null.</returns>
    Task<Sale?> GetByIdAsync(int saleId, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves all sales, including their details, using efficient data streaming.
    /// </summary>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An asynchronous enumerable collection of sales.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Adds a new sale, including all its details, to the repository in a single transaction.
    /// </summary>
    /// <param name="sale">The sale domain entity to add.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the added sale, including the generated ID.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken);
}
