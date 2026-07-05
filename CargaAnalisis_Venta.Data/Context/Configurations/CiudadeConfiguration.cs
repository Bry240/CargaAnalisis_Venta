using CargaAnalisis_Venta.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace CargaAnalisis_Venta.Data.Context.Configurations
{
    public partial class CiudadeConfiguration : IEntityTypeConfiguration<Ciudade>
    {
        public void Configure(EntityTypeBuilder<Ciudade> entity)
        {
            entity.HasKey(e => e.IdCiudad).HasName("PK__Ciudades__D4D3CCB09EE5C1D1");

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<Ciudade> entity);
    }
}
