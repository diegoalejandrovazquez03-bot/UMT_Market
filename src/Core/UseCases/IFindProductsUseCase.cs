using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories; // ProductFilter is here

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for finding products based on specified filter criteria.
/// </summary>
public interface IFindProductsUseCase
{
    /// <summary>
    /// Executes the use case to find products based on a filter.
    /// </summary>
    /// <param name="filter">The filter criteria to apply for product search.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An asynchronous enumerable collection of products matching the filter.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken);
}
