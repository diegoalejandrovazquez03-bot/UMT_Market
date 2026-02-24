namespace UTM_Market.Core.Repositories;

/// <summary>
/// Represents criteria for filtering products. This record is used by the IProductRepository.FindAsync method
/// to enable efficient and AOT-compatible searching without relying on reflection-heavy expression trees.
/// </summary>
public record ProductFilter
{
    /// <summary>
    /// Optional: Filter products by name (case-insensitive substring match).
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Optional: Filter products by SKU (exact match).
    /// </summary>
    public string? SKU { get; init; }

    /// <summary>
    /// Optional: Filter products by brand (case-insensitive substring match).
    /// </summary>
    public string? Brand { get; init; }

    /// <summary>
    /// Optional: Minimum price for filtering.
    /// </summary>
    public decimal? MinPrice { get; init; }

    /// <summary>
    /// Optional: Maximum price for filtering.
    /// </summary>
    public decimal? MaxPrice { get; init; }

    /// <summary>
    /// Optional: Minimum stock quantity for filtering.
    /// </summary>
    public int? MinStock { get; init; }

    /// <summary>
    /// Optional: Maximum stock quantity for filtering.
    /// </summary>
    public int? MaxStock { get; init; }
}
