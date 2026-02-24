namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents a single line item within a sale.
/// It captures a snapshot of the product and its price at the time of the transaction.
/// </summary>
/// <param name="Product">The product being sold.</param>
/// <param name="Quantity">The quantity of the product being sold.</param>
public class SaleDetail(Product Product, int Quantity)
{
    /// <summary>
    /// The product associated with this sale detail line.
    /// </summary>
    public Product Product { get; } = Product;

    /// <summary>
    /// The quantity of the product sold.
    /// </summary>
    public int Quantity { get; set; } = Quantity;

    /// <summary>
    /// The price of the product per unit at the time of sale.
    /// This is captured from the Product to preserve the historical price.
    /// </summary>
    public decimal UnitPrice { get; } = Product.Price;

    /// <summary>
    /// Calculates the total for this detail line.
    /// Uses an expression-bodied member for conciseness.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
