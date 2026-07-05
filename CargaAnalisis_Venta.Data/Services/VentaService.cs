using System.Globalization;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using CargaAnalisis_Venta.Data.Interfaces;
using CargaAnalisis_Venta.Data.Models;
using CargaAnalisis_Venta.Data.Models.Csv;
using CargaAnalisis_Venta.Data.Result;

namespace CargaAnalisis_Venta.Data.Services;

public class VentaService : IVentaService
{
    private readonly Analisis_VentaContext _context;
    public VentaService(Analisis_VentaContext context) => _context = context;

    public async Task<OperationResult<int>> CargarStagingAsync(string rutaOrdenes, string rutaDetalles)
    {
        if (!File.Exists(rutaOrdenes) || !File.Exists(rutaDetalles))
            return OperationResult<int>.Fail("Archivos CSV de ventas no encontrados.");

        Dictionary<string, OrdenCsv> ordenes;
        List<DetalleVentaCsv> detalles;

        try
        {
            using var r1 = new StreamReader(rutaOrdenes);
            using var c1 = new CsvReader(r1, CultureInfo.InvariantCulture);
            ordenes = c1.GetRecords<OrdenCsv>().ToDictionary(o => o.OrderID.Trim());

            using var r2 = new StreamReader(rutaDetalles);
            using var c2 = new CsvReader(r2, CultureInfo.InvariantCulture);
            detalles = c2.GetRecords<DetalleVentaCsv>().ToList();
        }
        catch (Exception ex)
        {
            return OperationResult<int>.Fail($"Error crítico leyendo CSV: {ex.Message}");
        }

        var staging = new List<StagingVenta>();
        var huerfanas = 0;

        foreach (var d in detalles)
        {
            var idVentaLimpio = d.OrderID?.Trim() ?? "";

            if (ordenes.TryGetValue(idVentaLimpio, out var orden))
            {
                staging.Add(new StagingVenta
                {
                    IdVenta = idVentaLimpio,
                    IdCliente = orden.CustomerID?.Trim(),
                    IdProducto = d.ProductID?.Trim(),
                    Cantidad = d.Quantity?.Trim(),
                    Total = d.TotalPrice?.Trim(), 
                    Fecha = orden.OrderDate?.Trim(),
                    Estado = orden.Status?.Trim()
                });
            }
            else
            {
                huerfanas++;
            }
        }

        await _context.StagingVentas.AddRangeAsync(staging);
        var filas = await _context.SaveChangesAsync();
        string msg = huerfanas > 0 ? $"{filas} filas a Staging ({huerfanas} ignoradas sin cabecera)" : $"{filas} filas a Staging";
        return OperationResult<int>.Ok(filas, msg);
    }

    public async Task<OperationResult<int>> TransformarYCargarMaestraAsync(int idFuente)
    {
        var pendientes = await _context.StagingVentas.ToListAsync();
        var errores = new List<string>();
        var procesados = new List<StagingVenta>();
        var nuevasVentas = new List<Venta>();

        var idsClientes = pendientes.Select(p => p.IdCliente).Distinct().ToList();
        var idsProductos = pendientes.Select(p => p.IdProducto).Distinct().ToList();

        var clientesValidos = (await _context.Clientes.Where(c => idsClientes.Contains(c.IdCliente)).Select(c => c.IdCliente).ToListAsync()).ToHashSet();
        var productosValidos = (await _context.Productos.Where(p => idsProductos.Contains(p.IdProducto)).Select(p => p.IdProducto).ToListAsync()).ToHashSet();

        foreach (var s in pendientes)
        {
            if (!clientesValidos.Contains(s.IdCliente)) { errores.Add($"IdVenta {s.IdVenta}: Cliente {s.IdCliente} no existe."); procesados.Add(s); continue; }
            if (!productosValidos.Contains(s.IdProducto)) { errores.Add($"IdVenta {s.IdVenta}: Producto {s.IdProducto} no existe."); procesados.Add(s); continue; }

            if (!int.TryParse(s.Cantidad, out var cantidad) || cantidad <= 0) { errores.Add($"IdVenta {s.IdVenta}: Cantidad inválida."); procesados.Add(s); continue; }

            if (!decimal.TryParse(s.Total, NumberStyles.Any, CultureInfo.InvariantCulture, out var totalCsv)) { errores.Add($"IdVenta {s.IdVenta}: Total inválido."); procesados.Add(s); continue; }
            if (!DateTime.TryParse(s.Fecha, out var fecha)) { errores.Add($"IdVenta {s.IdVenta}: Fecha inválida."); procesados.Add(s); continue; }

            var precioUnitario = totalCsv / cantidad;

            nuevasVentas.Add(new Venta
            {
                IdVenta = s.IdVenta,
                IdCliente = s.IdCliente,
                IdProducto = s.IdProducto,
                Cantidad = cantidad,
                Precio = precioUnitario,
                Total = totalCsv,
                Fecha = fecha,
                IdFuente = idFuente,
                Estado = s.Estado
            });

            procesados.Add(s);
        }

        await _context.Ventas.AddRangeAsync(nuevasVentas);
        await _context.SaveChangesAsync();

        _context.StagingVentas.RemoveRange(procesados);
        await _context.SaveChangesAsync();

        var res = OperationResult<int>.Ok(nuevasVentas.Count, $"{nuevasVentas.Count} ventas procesadas y cargadas a la tabla maestra.");
        res.Errors = errores;
        return res;
    }
}