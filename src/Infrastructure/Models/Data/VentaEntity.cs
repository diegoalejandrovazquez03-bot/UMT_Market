namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Maps to the 'Venta' table in the database. AOT-compatible data-only class.
/// </summary>
public class VentaEntity(int VentaID, string Folio, DateTime FechaVenta)
{
    public int VentaID { get; init; } = VentaID;
    public string Folio { get; set; } = Folio;
    public DateTime FechaVenta { get; set; } = FechaVenta;
    public int TotalArticulos { get; set; }
    public decimal TotalVenta { get; set; }
    public byte Estatus { get; set; } // 1=Pending, 2=Completed, 3=Cancelled
    public List<DetalleVentaEntity> Detalles { get; } = new();
}
