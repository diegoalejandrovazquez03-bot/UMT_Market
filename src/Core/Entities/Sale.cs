namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents the aggregate root for a sale transaction.
/// It encapsulates all details and rules related to a single sale.
/// </summary>
/// <param name="SaleID">The unique identifier for the sale.</param>
/// <param name="Folio">A unique string identifier for the sale document.</param>
public class Sale(int SaleID, string Folio, DateTime SaleDate)
{
    public int SaleID { get; } = SaleID;
    public string Folio { get; set; } = Folio;

    /// <summary>
    /// The date and time when the sale was recorded.
    /// </summary>
    public DateTime SaleDate { get; } = SaleDate;

    /// <summary>
    /// The current status of the sale (e.g., Pending, Completed).
    /// </summary>
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    /// <summary>
    /// The collection of line items that make up this sale.
    /// </summary>
    public List<SaleDetail> Details { get; } = new();

    /// <summary>
    /// Calculates the total number of items across all detail lines.
    /// C# LINQ + expression-bodied member for a clean, declarative style.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Calculates the grand total for the entire sale.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);

    /// <summary>
    /// Adds a product to the sale, creating a new detail line.
    /// </summary>
    /// <param name="product">The product to add.</param>
    /// <param name="quantity">The quantity to add.</param>
    public void AddDetail(Product product, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        }

        // Prevents adding the same product multiple times; logic could be to update quantity instead.
        if (Details.Any(d => d.Product.ProductID == product.ProductID))
        {
            throw new InvalidOperationException("Product already exists in this sale. Consider updating quantity instead.");
        }

        Details.Add(new SaleDetail(product, quantity));
    }
}
