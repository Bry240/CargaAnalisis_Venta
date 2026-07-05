using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CargaAnalisis_Venta.Data.Result;

namespace CargaAnalisis_Venta.Data.Interfaces;

public interface IProductoService
{
    Task<OperationResult<int>> CargarStagingAsync(string rutaCsv);
    Task<OperationResult<int>> TransformarYCargarMaestraAsync(int idFuente);
}
