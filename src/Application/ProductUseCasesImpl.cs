using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories; // For IProductRepository and ProductFilter
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

/// <summary>
/// Implements the use case for retrieving all products.
/// </summary>
public class GetAllProductsUseCaseImpl(IProductRepository productRepository) : IGetAllProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken)
    {
        return productRepository.GetAllAsync(cancellationToken);
    }
}

/// <summary>
/// Implements the use case for retrieving a single product by its unique identifier.
/// </summary>
public class GetProductByIdUseCaseImpl(IProductRepository productRepository) : IGetProductByIdUseCase
{
    public async Task<Product?> ExecuteAsync(int productId, CancellationToken cancellationToken)
    {
        if (productId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(productId), "Product ID must be positive.");
        }
        return await productRepository.GetByIdAsync(productId, cancellationToken);
    }
}

/// <summary>
/// Implements the use case for finding products based on specified filter criteria.
/// </summary>
public class FindProductsUseCaseImpl(IProductRepository productRepository) : IFindProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return productRepository.FindAsync(filter, cancellationToken);
    }
}

/// <summary>
/// Implements the use case for creating a new product.
/// </summary>
public class CreateProductUseCaseImpl(IProductRepository productRepository) : ICreateProductUseCase
{
    public async Task<Product> ExecuteAsync(Product product, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            throw new ArgumentException("Product name cannot be empty.", nameof(product.Name));
        }
        if (product.Price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(product.Price), "Product price cannot be negative.");
        }
        if (product.Stock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(product.Stock), "Product stock cannot be negative.");
        }

        // Additional business rules could go here (e.g., check for duplicate SKU)

        return await productRepository.AddAsync(product, cancellationToken);
    }
}

/// <summary>
/// Implements the use case for updating an existing product.
/// </summary>
public class UpdateProductUseCaseImpl(IProductRepository productRepository) : IUpdateProductUseCase
{
    public async Task<bool> ExecuteAsync(Product product, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (product.ProductID <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(product.ProductID), "Product ID must be positive for update.");
        }
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            throw new ArgumentException("Product name cannot be empty.", nameof(product.Name));
        }
        if (product.Price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(product.Price), "Product price cannot be negative.");
        }
        if (product.Stock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(product.Stock), "Product stock cannot be negative.");
        }

        // Check if product exists before updating (optional, repository might handle this)
        var existingProduct = await productRepository.GetByIdAsync(product.ProductID, cancellationToken);
        if (existingProduct == null)
        {
            throw new InvalidOperationException($"Product with ID {product.ProductID} not found.");
        }

        return await productRepository.UpdateAsync(product, cancellationToken);
    }
}

/// <summary>
/// Implements the use case for updating the stock quantity of a specific product.
/// </summary>
public class UpdateProductStockUseCaseImpl(IProductRepository productRepository) : IUpdateProductStockUseCase
{
    public async Task<bool> ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken)
    {
        if (productId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(productId), "Product ID must be positive.");
        }
        if (newStock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newStock), "New stock quantity cannot be negative.");
        }

        // Check if product exists (optional, repository might handle this)
        var existingProduct = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (existingProduct == null)
        {
            throw new InvalidOperationException($"Product with ID {productId} not found.");
        }

        return await productRepository.UpdateStockAsync(productId, newStock, cancellationToken);
    }
}
