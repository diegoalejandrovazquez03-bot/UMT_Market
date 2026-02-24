namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Maps to the 'DetalleVenta' table. AOT-compatible data-only class.
/// </summary>
public class DetalleVentaEntity(int DetalleID, int VentaID, int ProductoID)
{
    public int DetalleID { get; init; } = DetalleID;
    public int VentaID { get; init; } = VentaID;
    public int ProductoID { get; init; } = ProductoID;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal TotalDetalle { get; set; }
}
