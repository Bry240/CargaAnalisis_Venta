using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CargaAnalisis_Venta.Data.Models;
using CargaAnalisis_Venta.Data.Interfaces;
using CargaAnalisis_Venta.Data.Services;

// 1. CONFIGURACIÓN DEL HOST Y BASE DE DATOS
var builder = Host.CreateApplicationBuilder(args);

string connectionString = "Server=Bry\\SQLEXPRESS;Database=Analisis_Venta;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<Analisis_VentaContext>(options =>
    options.UseSqlServer(connectionString));

// 2. INYECCIÓN DE DEPENDENCIAS
builder.Services.AddScoped<IFuenteDatoService, FuenteDatoService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IVentaService, VentaService>();

using var host = builder.Build();
using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;

// 3. EJECUCIÓN DEL PROCESO ETL
try
{
    Console.WriteLine("=================================================");
    Console.WriteLine(" INICIANDO PROCESO ETL - BIG DATA");
    Console.WriteLine("=================================================\n");

    var fuenteService = services.GetRequiredService<IFuenteDatoService>();
    var productoService = services.GetRequiredService<IProductoService>();
    var clienteService = services.GetRequiredService<IClienteService>();
    var ventaService = services.GetRequiredService<IVentaService>();

    // A. Registrar Fuente de Datos
    int idFuente = await fuenteService.ObtenerOCrearAsync("Carga Automática CSV", "CSV Local", "Carga principal del sistema");
    Console.WriteLine($"[OK] Fuente de datos registrada con éxito (ID: {idFuente})");

    // B. Procesar Productos
    Console.WriteLine("\n--- 📦 PROCESANDO PRODUCTOS ---");
    var resExtProd = await productoService.CargarStagingAsync("Data/products.csv");
    Console.WriteLine($"Extracción: {resExtProd.Message}");
    if (resExtProd.Success)
    {
        var resCargaProd = await productoService.TransformarYCargarMaestraAsync(idFuente);
        Console.WriteLine($"Carga: {resCargaProd.Message}");
        Console.WriteLine($"-> Rechazados por validación: {resCargaProd.Errors.Count}");
        resCargaProd.Errors.ForEach(e => Console.WriteLine($"   ⚠️ {e}"));
    }

    // C. Procesar Clientes
    Console.WriteLine("\n--- 👥 PROCESANDO CLIENTES ---");
    var resExtCli = await clienteService.CargarStagingAsync("Data/customers.csv");
    Console.WriteLine($"Extracción: {resExtCli.Message}");
    if (resExtCli.Success)
    {
        var resCargaCli = await clienteService.TransformarYCargarMaestraAsync(idFuente);
        Console.WriteLine($"Carga: {resCargaCli.Message}");
        Console.WriteLine($"-> Rechazados por validación: {resCargaCli.Errors.Count}");
        resCargaCli.Errors.ForEach(e => Console.WriteLine($"   ⚠️ {e}"));
    }

    // D. Procesar Ventas
    Console.WriteLine("\n--- 💰 PROCESANDO VENTAS ---");
    var resExtVen = await ventaService.CargarStagingAsync("Data/orders.csv", "Data/order_details.csv");
    Console.WriteLine($"Extracción: {resExtVen.Message}");
    if (resExtVen.Success)
    {
        var resCargaVen = await ventaService.TransformarYCargarMaestraAsync(idFuente);
        Console.WriteLine($"Carga: {resCargaVen.Message}");
        Console.WriteLine($"-> Rechazadas por validación: {resCargaVen.Errors.Count}");
        resCargaVen.Errors.ForEach(e => Console.WriteLine($"   ⚠️ {e}"));
    }

    Console.WriteLine("\n=================================================");
    Console.WriteLine(" ✅ PROCESO ETL FINALIZADO CON ÉXITO");
    Console.WriteLine("=================================================");
}
catch (Exception ex)
{
    Console.WriteLine("\n=================================================");
    Console.WriteLine($" ❌ ERROR FATAL EN LA EJECUCIÓN DEL ETL");
    Console.WriteLine("=================================================");
    Console.WriteLine(ex.Message);
}