using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for retrieving a single product by its unique identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the use case to retrieve a product by its ID.
    /// </summary>
    /// <param name="productId">The unique identifier of the product.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the product if found, otherwise null.</returns>
    Task<Product?> ExecuteAsync(int productId, CancellationToken cancellationToken);
}
