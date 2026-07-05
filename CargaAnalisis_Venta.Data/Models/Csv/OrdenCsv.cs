using CsvHelper.Configuration.Attributes;

namespace CargaAnalisis_Venta.Data.Models.Csv;

public class OrdenCsv
{
     public string OrderID { get; set; } = default!;
     public string CustomerID { get; set; } = default!;
    public string OrderDate { get; set; } = default!;
    public string Status { get; set; } = default!;
}
