using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargaAnalisis_Venta.Data.Interfaces;

public interface IFuenteDatoService
{
    Task<int> ObtenerOCrearAsync(string nombre, string tipoFuente, string? descripcion = null);
}
