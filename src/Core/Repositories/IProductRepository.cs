using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Defines the contract for product data access operations, abstracting persistence details
/// and working solely with the domain 'Product' entity. Designed for AOT compatibility.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Retrieves all products asynchronously, allowing for efficient data streaming.
    /// </summary>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An asynchronous enumerable collection of products.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves a single product by its unique identifier.
    /// </summary>
    /// <param name="productId">The unique identifier of the product.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the product if found, otherwise null.</returns>
    Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken);

    /// <summary>
    /// Finds products based on specified filter criteria.
    /// This method uses a concrete 'ProductFilter' object to avoid reflection-heavy expression trees.
    /// </summary>
    /// <param name="filter">The filter criteria to apply for product search.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An asynchronous enumerable collection of products matching the filter.</returns>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a new product to the repository.
    /// </summary>
    /// <param name="product">The product domain entity to add.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the added product (possibly with updated ID).</returns>
    Task<Product> AddAsync(Product product, CancellationToken cancellationToken);

    /// <summary>
    /// Updates an existing product in the repository.
    /// </summary>
    /// <param name="product">The product domain entity with updated information.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates if the product was updated.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken);

    /// <summary>
    /// Updates the stock quantity of a specific product atomically.
    /// This is an optimized method for partial updates to avoid fetching and saving the entire entity.
    /// </summary>
    /// <param name="productId">The unique identifier of the product to update.</param>
    /// <param name="newStock">The new stock quantity for the product.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates if the stock was updated.</returns>
    Task<bool> UpdateStockAsync(int productId, int newStock, CancellationToken cancellationToken);
}
