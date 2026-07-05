using CargaAnalisis_Venta.Data.Result;

namespace CargaAnalisis_Venta.Data.Interfaces;

public interface IVentaService
{
    Task<OperationResult<int>> CargarStagingAsync(string rutaOrdenes, string rutaDetalles);
    Task<OperationResult<int>> TransformarYCargarMaestraAsync(int idFuente);
}