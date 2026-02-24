using System.Threading;
using System.Threading.Tasks;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for updating the stock quantity of a specific product.
/// This is a specialized use case to handle partial updates efficiently.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the use case to update the stock quantity of a product.
    /// </summary>
    /// <param name="productId">The unique identifier of the product to update.</param>
    /// <param name="newStock">The new stock quantity for the product.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates if the stock was updated.</returns>
    Task<bool> ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken);
}
