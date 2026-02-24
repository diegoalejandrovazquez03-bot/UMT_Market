namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents the status of a sale transaction.
/// </summary>
public enum SaleStatus
{
    /// <summary>
    /// The sale has been created but not yet finalized.
    /// </summary>
    Pending,

    /// <summary>
    /// The sale has been completed and paid.
    /// </summary>
    Completed,

    /// <summary>
    /// The sale has been cancelled.
    /// </summary>
    Cancelled
}
