using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for retrieving all products.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the use case to retrieve an asynchronous stream of all products.
    /// </summary>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An asynchronous enumerable collection of products.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken);
}
