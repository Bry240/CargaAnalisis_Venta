using CargaAnalisis_Venta.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace CargaAnalisis_Venta.Data.Context.Configurations
{
    public partial class StagingProductoConfiguration : IEntityTypeConfiguration<StagingProducto>
    {
        public void Configure(EntityTypeBuilder<StagingProducto> entity)
        {
            entity
                .HasNoKey()
                .ToTable("staging_Productos");

            entity.Property(e => e.Categoria)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IdProducto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Precio)
                .HasMaxLength(255)
                .IsUnicode(false);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<StagingProducto> entity);
    }
}
