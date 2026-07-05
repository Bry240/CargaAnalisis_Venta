#nullable disable


namespace CargaAnalisis_Venta.Data.Models;

public partial class Venta
{
    public int IdLineaVenta { get; set; }

    public string IdVenta { get; set; }

    public string IdCliente { get; set; }

    public string IdProducto { get; set; }

    public int Cantidad { get; set; }

    public decimal Precio { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Total { get; set; }

    public int IdFuente { get; set; }

    public string Estado { get; set; }
}