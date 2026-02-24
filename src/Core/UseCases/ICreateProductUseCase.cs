using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for creating a new product.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the use case to create a new product.
    /// </summary>
    /// <param name="product">The product domain entity to create.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the created product (with assigned ID).</returns>
    Task<Product> ExecuteAsync(Product product, CancellationToken cancellationToken);
}
