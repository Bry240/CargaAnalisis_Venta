using System.Globalization;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using CargaAnalisis_Venta.Data.Interfaces;
using CargaAnalisis_Venta.Data.Models;
using CargaAnalisis_Venta.Data.Models.Csv;
using CargaAnalisis_Venta.Data.Result;

namespace CargaAnalisis_Venta.Data.Services;

public class ClienteService : IClienteService
{
    private readonly Analisis_VentaContext _context;
    public ClienteService(Analisis_VentaContext context) => _context = context;

    public async Task<OperationResult<int>> CargarStagingAsync(string rutaCsv)
    {
        if (!File.Exists(rutaCsv))
            return OperationResult<int>.Fail($"Error: El archivo no fue encontrado en la ruta '{rutaCsv}'");

        List<ClienteCsv> registros;

        try
        {
            using var reader = new StreamReader(rutaCsv);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            registros = csv.GetRecords<ClienteCsv>().ToList();
        }
        catch (Exception ex)
        {
            return OperationResult<int>.Fail($"Error crítico leyendo el CSV {rutaCsv}: {ex.Message}");
        }

        var staging = registros.Select(r => new StagingCliente
        {
            IdCliente = r.CustomerID,
            Nombre = $"{r.FirstName} {r.LastName}".Trim(),
            Email = r.Email,
            Telefono = r.Phone,
            Ciudad = r.City,
            Pais = r.Country
        });

        await _context.StagingClientes.AddRangeAsync(staging);
        var filas = await _context.SaveChangesAsync();

        return OperationResult<int>.Ok(filas, $"{filas} filas cargadas a staging_Clientes");
    }

    public async Task<OperationResult<int>> TransformarYCargarMaestraAsync(int idFuente)
    {
        var pendientes = await _context.StagingClientes.ToListAsync();
        var errores = new List<string>();
        var procesados = new List<StagingCliente>();
        var cargados = 0;

        var paisesCache = await _context.Paises.ToDictionaryAsync(p => p.Nombre, p => p.IdPais);
        var ciudadesCache = await _context.Ciudades
            .ToDictionaryAsync(c => (c.Nombre, c.IdPais), c => c.IdCiudad);

        var idsEnLote = pendientes.Select(s => s.IdCliente).ToList();
        var clientesExistentes = await _context.Clientes
            .Where(c => idsEnLote.Contains(c.IdCliente))
            .ToDictionaryAsync(c => c.IdCliente);

        foreach (var s in pendientes)
        {
            if (string.IsNullOrWhiteSpace(s.Nombre))
            {
                errores.Add($"IdCliente {s.IdCliente}: Nombre vacío");
                continue;
            }
            if (string.IsNullOrWhiteSpace(s.Pais) || string.IsNullOrWhiteSpace(s.Ciudad))
            {
                errores.Add($"IdCliente {s.IdCliente}: Ciudad/País vacío");
                continue;
            }

            if (!paisesCache.TryGetValue(s.Pais, out var idPais))
            {
                var nuevoPais = new Paise { Nombre = s.Pais };
                _context.Paises.Add(nuevoPais);
                await _context.SaveChangesAsync();
                idPais = nuevoPais.IdPais;
                paisesCache[s.Pais] = idPais;
            }

            var claveCiudad = (s.Ciudad, idPais);
            if (!ciudadesCache.TryGetValue(claveCiudad, out var idCiudad))
            {
                var nuevaCiudad = new Ciudade { Nombre = s.Ciudad, IdPais = idPais };
                _context.Ciudades.Add(nuevaCiudad);
                await _context.SaveChangesAsync();
                idCiudad = nuevaCiudad.IdCiudad;
                ciudadesCache[claveCiudad] = idCiudad;
            }

            if (!clientesExistentes.TryGetValue(s.IdCliente, out var cliente))
            {
                cliente = new Cliente { IdCliente = s.IdCliente };
                _context.Clientes.Add(cliente);
                clientesExistentes[s.IdCliente] = cliente;
            }

            cliente.Nombre = s.Nombre;
            cliente.Email = s.Email;
            cliente.Telefono = s.Telefono;
            cliente.IdCiudad = idCiudad;
            cliente.IdFuente = idFuente;

            procesados.Add(s);
            cargados++;
        }

        await _context.SaveChangesAsync();
        _context.StagingClientes.RemoveRange(procesados);
        await _context.SaveChangesAsync();

        var resultado = OperationResult<int>.Ok(cargados, $"{cargados} clientes procesados.");
        resultado.Errors = errores;
        return resultado;
    }
}
