using CsvHelper.Configuration.Attributes;

namespace CargaAnalisis_Venta.Data.Models.Csv;

public class ProductoCsv
{
     public string ProductID { get; set; } = default!;
     public string ProductName { get; set; } = default!;
     public string Category { get; set; } = default!;
     public string Price { get; set; } = default!;
     public string Stock { get; set; } = default!;
}
