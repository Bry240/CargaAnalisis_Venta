
using CsvHelper.Configuration.Attributes;

namespace CargaAnalisis_Venta.Data.Models.Csv
{
    public class DetalleVentaCsv
    {
        public string OrderID { get; set; } = default!;
        public string ProductID { get; set; } = default!;
        public string Quantity { get; set; } = default!;
        public string TotalPrice { get; set; } = default!;
    }
}
