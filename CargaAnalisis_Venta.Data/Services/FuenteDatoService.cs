using CargaAnalisis_Venta.Data.Interfaces;
using CargaAnalisis_Venta.Data.Models;
using Microsoft.EntityFrameworkCore;


namespace CargaAnalisis_Venta.Data.Services;

public class FuenteDatoService : IFuenteDatoService
{
    private readonly Analisis_VentaContext _context;
    public FuenteDatoService(Analisis_VentaContext context) => _context = context;

    public async Task<int> ObtenerOCrearAsync(string nombre, string tipoFuente, string? descripcion = null)
    {
        var existente = await _context.FuenteDatos
            .FirstOrDefaultAsync(f => f.Nombre == nombre && f.TipoFuente == tipoFuente);
        if (existente != null) return existente.IdFuente;

        var nueva = new FuenteDato
        {
            Nombre = nombre,
            TipoFuente = tipoFuente,
            Descripcion = descripcion,
            FechaCarga = DateTime.Now
        };
        _context.FuenteDatos.Add(nueva);
        await _context.SaveChangesAsync();
        return nueva.IdFuente;
    }
}
