using CargaAnalisis_Venta.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace CargaAnalisis_Venta.Data.Context.Configurations
{
    public partial class StagingVentaConfiguration : IEntityTypeConfiguration<StagingVenta>
    {
        public void Configure(EntityTypeBuilder<StagingVenta> entity)
        {
            entity
                .HasNoKey()
                .ToTable("staging_Ventas");

            entity.Property(e => e.Cantidad)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Precio)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Fecha)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IdCliente)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IdProducto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IdVenta)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Total)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(255)
                .IsUnicode(false);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<StagingVenta> entity);
    }
}
