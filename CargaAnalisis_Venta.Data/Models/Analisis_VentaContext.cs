using Microsoft.EntityFrameworkCore;

#nullable disable

namespace CargaAnalisis_Venta.Data.Models;

public partial class Analisis_VentaContext : DbContext
{
    public Analisis_VentaContext(DbContextOptions<Analisis_VentaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Ciudade> Ciudades { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<FuenteDato> FuenteDatos { get; set; }

    public virtual DbSet<Paise> Paises { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<StagingCliente> StagingClientes { get; set; }

    public virtual DbSet<StagingProducto> StagingProductos { get; set; }

    public virtual DbSet<StagingVenta> StagingVentas { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new Configurations.CategoriaConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.CiudadeConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ClienteConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.FuenteDatoConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.PaiseConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ProductoConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.StagingClienteConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.StagingProductoConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.StagingVentaConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.VentaConfiguration());

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
