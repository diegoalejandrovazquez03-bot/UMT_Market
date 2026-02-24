using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for updating an existing product.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the use case to update an existing product.
    /// </summary>
    /// <param name="product">The product domain entity with updated information.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates if the product was updated.</returns>
    Task<bool> ExecuteAsync(Product product, CancellationToken cancellationToken);
}
