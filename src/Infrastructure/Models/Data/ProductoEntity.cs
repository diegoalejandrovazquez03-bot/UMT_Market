namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Represents a product data entity, mapping directly to the 'Producto' table in the database.
/// This is a partial class for future extension and is designed for AOT compatibility.
/// </summary>
/// <param name="ProductoID">The unique identifier for the product.</param>
/// <param name="Nombre">The name of the product.</param>
/// <param name="SKU">The Stock Keeping Unit.</param>
/// <param name="Marca">The brand of the product.</param>
public partial class ProductoEntity(int ProductoID, string Nombre, string SKU, string? Marca)
{
    public int ProductoID { get; init; } = ProductoID; // Use init for primary key
    public string Nombre { get; set; } = Nombre;
    public string SKU { get; set; } = SKU;
    public string? Marca { get; set; } = Marca;

    /// <summary>
    /// The selling price of the product, mapped from DECIMAL(19,4).
    /// Implements CHECK ([Precio] >= 0) constraint using C# 14 'field' keyword.
    /// </summary>
    public decimal Precio
    {
        get => field;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Product price cannot be negative.");
            }
            field = value;
        }
    }

    /// <summary>
    /// The available stock quantity of the product.
    /// Implements CHECK ([Stock] >= 0) constraint using C# 14 'field' keyword.
    /// </summary>
    public int Stock
    {
        get => field;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Stock quantity cannot be negative.");
            }
            field = value;
        }
    }
}
