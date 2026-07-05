using System.Globalization;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using CargaAnalisis_Venta.Data.Interfaces;
using CargaAnalisis_Venta.Data.Models;
using CargaAnalisis_Venta.Data.Models.Csv;
using CargaAnalisis_Venta.Data.Result;

namespace CargaAnalisis_Venta.Data.Services;

public class ProductoService : IProductoService
{
    private readonly Analisis_VentaContext _context;
    public ProductoService(Analisis_VentaContext context) => _context = context;

    public async Task<OperationResult<int>> CargarStagingAsync(string rutaCsv)
    {
        if (!File.Exists(rutaCsv))
            return OperationResult<int>.Fail($"Error: El archivo no fue encontrado en la ruta '{rutaCsv}'");

        List<ProductoCsv> registros;

        try
        {
            using var reader = new StreamReader(rutaCsv);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            registros = csv.GetRecords<ProductoCsv>().ToList();
        }
        catch (Exception ex)
        {
            return OperationResult<int>.Fail($"Error crítico leyendo el CSV {rutaCsv}: {ex.Message}");
        }

        var staging = registros.Select(r => new StagingProducto
        {
            IdProducto = r.ProductID,
            Nombre = r.ProductName,
            Categoria = r.Category,
            Precio = r.Price,
            Stock = r.Stock
        });

        await _context.StagingProductos.AddRangeAsync(staging);
        var filas = await _context.SaveChangesAsync();

        return OperationResult<int>.Ok(filas, $"{filas} filas cargadas a staging_Productos");
    }

    public async Task<OperationResult<int>> TransformarYCargarMaestraAsync(int idFuente)
    {
        var pendientes = await _context.StagingProductos.ToListAsync();
        var errores = new List<string>();
        var procesados = new List<StagingProducto>();
        var cargados = 0;

        var categoriasCache = await _context.Categorias
            .ToDictionaryAsync(c => c.Nombre, c => c.IdCategoria);

        var idsEnLote = pendientes.Select(s => s.IdProducto).ToList();
        var productosExistentes = await _context.Productos
            .Where(p => idsEnLote.Contains(p.IdProducto))
            .ToDictionaryAsync(p => p.IdProducto);

        foreach (var s in pendientes)
        {
            if (string.IsNullOrWhiteSpace(s.Nombre))
            {
                errores.Add($"IdProducto {s.IdProducto}: Nombre vacío");
                continue;
            }
            if (!decimal.TryParse(s.Precio, NumberStyles.Any, CultureInfo.InvariantCulture, out var precio))
            {
                errores.Add($"IdProducto {s.IdProducto}: Precio inválido ('{s.Precio}')");
                continue;
            }
            if (!int.TryParse(s.Stock, out var stock))
            {
                errores.Add($"IdProducto {s.IdProducto}: Stock inválido ('{s.Stock}')");
                continue;
            }

            if (!categoriasCache.TryGetValue(s.Categoria!, out var idCategoria))
            {
                var nuevaCategoria = new Categoria { Nombre = s.Categoria! };
                _context.Categorias.Add(nuevaCategoria);
                await _context.SaveChangesAsync();
                idCategoria = nuevaCategoria.IdCategoria;
                categoriasCache[s.Categoria!] = idCategoria;
            }

            if (!productosExistentes.TryGetValue(s.IdProducto, out var producto))
            {
                producto = new Producto { IdProducto = s.IdProducto };
                _context.Productos.Add(producto);
                productosExistentes[s.IdProducto] = producto;
            }

            producto.Nombre = s.Nombre;
            producto.IdCategoria = idCategoria;
            producto.Precio = precio;
            producto.Cantidad = stock;
            producto.IdFuente = idFuente;

            procesados.Add(s);
            cargados++;
        }

        await _context.SaveChangesAsync();
        _context.StagingProductos.RemoveRange(procesados);
        await _context.SaveChangesAsync();

        var resultado = OperationResult<int>.Ok(cargados, $"{cargados} productos procesados.");
        resultado.Errors = errores;
        return resultado;
    }
}