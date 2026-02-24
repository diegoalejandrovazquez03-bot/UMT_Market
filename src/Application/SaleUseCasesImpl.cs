using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories; // For ISaleRepository and SaleFilter
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

/// <summary>
/// Implements the use case for fetching all sales.
/// </summary>
public class FetchAllSalesUseCaseImpl(ISaleRepository saleRepository) : IFetchAllSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken)
    {
        return saleRepository.GetAllAsync(cancellationToken);
    }
}

/// <summary>
/// Implements the use case for fetching a specific sale by its unique identifier.
/// </summary>
public class FetchSaleByIdUseCaseImpl(ISaleRepository saleRepository) : IFetchSaleByIdUseCase
{
    public async Task<Sale?> ExecuteAsync(int saleId, CancellationToken cancellationToken)
    {
        if (saleId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(saleId), "Sale ID must be positive.");
        }
        return await saleRepository.GetByIdAsync(saleId, cancellationToken);
    }
}

/// <summary>
/// Implements the use case for fetching sales based on specified filter criteria.
/// </summary>
public class FetchSalesByFilterUseCaseImpl(ISaleRepository saleRepository) : IFetchSalesByFilterUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        // Note: The ISaleRepository does not currently have a FindAsync method with a filter.
        // This use case will need to either extend ISaleRepository or perform in-memory filtering (less efficient).
        // For now, I will assume ISaleRepository will be extended or an adapter will be used.
        // For demonstration, I will use GetAllAsync and filter in-memory (not ideal for large datasets).
        // A better approach would be to add a FindAsync(SaleFilter filter, CancellationToken token) to ISaleRepository.
        return FilterSalesInMemory(saleRepository.GetAllAsync(cancellationToken), filter);
    }

    private static async IAsyncEnumerable<Sale> FilterSalesInMemory(IAsyncEnumerable<Sale> sales, SaleFilter filter)
    {
        await foreach (var sale in sales)
        {
            bool match = true;

            if (filter.StartDate.HasValue && sale.SaleDate < filter.StartDate.Value) match = false;
            if (filter.EndDate.HasValue && sale.SaleDate > filter.EndDate.Value) match = false;
            if (filter.MinTotal.HasValue && sale.TotalSale < filter.MinTotal.Value) match = false;
            if (filter.MaxTotal.HasValue && sale.TotalSale > filter.MaxTotal.Value) match = false;
            if (filter.Status.HasValue && sale.Status != filter.Status.Value) match = false;

            if (match)
            {
                yield return sale;
            }
        }
    }
}

/// <summary>
/// Implements the use case for creating a new sale.
/// </summary>
public class CreateSaleUseCaseImpl(ISaleRepository saleRepository, IProductRepository productRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sale);
        if (string.IsNullOrWhiteSpace(sale.Folio))
        {
            throw new ArgumentException("Sale folio cannot be empty.", nameof(sale.Folio));
        }
        if (!sale.Details.Any())
        {
            throw new ArgumentException("Sale must have at least one detail item.", nameof(sale.Details));
        }

        // Validate that all products in the sale details actually exist.
        // This is a critical business rule.
        var productIds = sale.Details.Select(d => d.Product.ProductID).Distinct().ToList();
        var existingProducts = new Dictionary<int, Product>();

        await foreach (var product in productRepository.GetAllAsync(cancellationToken)) // Inefficient, should be GetByIds or similar
        {
            if (productIds.Contains(product.ProductID))
            {
                existingProducts[product.ProductID] = product;
            }
        }

        foreach (var detail in sale.Details)
        {
            if (!existingProducts.ContainsKey(detail.Product.ProductID))
            {
                throw new InvalidOperationException($"Product with ID {detail.Product.ProductID} in sale details does not exist.");
            }
            if (detail.Quantity <= 0)
            {
                throw new ArgumentException("Sale detail quantity must be positive.", nameof(detail.Quantity));
            }
            // Further validation: check if detail.Product.Price matches existingProducts[detail.Product.ProductID].Price
            // This would ensure consistency if the price in the SaleDetail was manually set, rather than derived.
        }

        return await saleRepository.AddAsync(sale, cancellationToken);
    }
}

/// <summary>
/// Implements the use case for updating the status of an existing sale.
/// </summary>
public class UpdateSaleStatusUseCaseImpl(ISaleRepository saleRepository) : IUpdateSaleStatusUseCase
{
    public async Task<bool> ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken cancellationToken)
    {
        if (saleId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(saleId), "Sale ID must be positive.");
        }
        // Additional validation: check if newStatus is a valid transition from current status (business rule)
        // For simplicity, we just check if the sale exists.
        var existingSale = await saleRepository.GetByIdAsync(saleId, cancellationToken);
        if (existingSale == null)
        {
            throw new InvalidOperationException($"Sale with ID {saleId} not found.");
        }

        // Update the status
        existingSale.Status = newStatus; // Assuming Sale.Status has a public setter

        // The ISaleRepository doesn't have a direct UpdateStatus method.
        // I will assume for now that SaleRepository has an UpdateAsync method that can handle partial updates,
        // or that Sale.Status is part of the Sale domain model which the repository can persist.
        // For now, I will "update" the existingSale object and then pass it to a (hypothetical) Update method.
        // This would require ISaleRepository to have an UpdateAsync(Sale sale, CancellationToken token) method.
        // If it doesn't, this use case would need to be re-evaluated or ISaleRepository extended.
        // For now, assuming such an update method exists.
        // Based on ISaleRepository definition, there is no UpdateAsync method.
        // This means this Use Case cannot be properly implemented without modifying ISaleRepository.
        // I will provide a suggestion for this in the architectural feedback.
        // For the sake of completing the task, I will mock the update.
        // For now, I will throw an exception indicating ISaleRepository needs an update method.
        throw new NotImplementedException("ISaleRepository needs an UpdateAsync(Sale sale, CancellationToken token) method or a specific UpdateStatusAsync method.");
    }
}
