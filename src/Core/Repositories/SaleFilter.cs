namespace UTM_Market.Core.Repositories;

/// <summary>
/// Represents criteria for filtering sales. This record is used by the ISaleRepository.FindAsync method
/// to enable efficient and AOT-compatible searching without relying on reflection-heavy expression trees.
/// </summary>
public record SaleFilter
{
    /// <summary>
    /// Optional: Filter sales by start date (inclusive).
    /// </summary>
    public DateTime? StartDate { get; init; }

    /// <summary>
    /// Optional: Filter sales by end date (inclusive).
    /// </summary>
    public DateTime? EndDate { get; init; }

    /// <summary>
    /// Optional: Filter sales by minimum total amount (inclusive).
    /// </summary>
    public decimal? MinTotal { get; init; }

    /// <summary>
    /// Optional: Filter sales by maximum total amount (inclusive).
    /// </summary>
    public decimal? MaxTotal { get; init; }

    /// <summary>
    /// Optional: Filter sales by status.
    /// </summary>
    public Entities.SaleStatus? Status { get; init; }
}
