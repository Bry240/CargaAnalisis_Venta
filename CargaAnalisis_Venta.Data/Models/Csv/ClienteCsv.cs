using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CsvHelper.Configuration.Attributes;

namespace CargaAnalisis_Venta.Data.Models.Csv;

public class ClienteCsv
{
    public string CustomerID { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Country { get; set; } = default!;
}