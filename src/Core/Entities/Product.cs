namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents a product in the UTM Market inventory.
/// This is a pure domain entity with no dependencies on persistence frameworks.
/// </summary>
/// <param name="ProductID">The unique identifier for the product.</param>
/// <param name="Name">The name of the product.</param>
/// <param name="SKU">The Stock Keeping Unit.</param>
/// <param name="Brand">The brand of the product.</param>
public class Product(int ProductID, string Name, string SKU, string Brand)
{
    public int ProductID { get; } = ProductID;
    public string Name { get; set; } = Name;
    public string SKU { get; set; } = SKU;
    public string Brand { get; set; } = Brand;

    /// <summary>
    /// The selling price of the product.
    /// C# 14 'field' keyword is used to enforce the business rule that price cannot be negative.
    /// </summary>
    public decimal Price
    {
        get => field;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Product price cannot be negative.");
            }
            field = value;
        }
    }

    /// <summary>
    /// The available stock quantity of the product.
    /// C# 14 'field' keyword enforces the business rule that stock cannot be negative.
    /// </summary>
    public int Stock
    {
        get => field;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Stock quantity cannot be negative.");
            }
            field = value;
        }
    }
}
