using CargaAnalisis_Venta.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace CargaAnalisis_Venta.Data.Context.Configurations
{
    public partial class PaiseConfiguration : IEntityTypeConfiguration<Paise>
    {
        public void Configure(EntityTypeBuilder<Paise> entity)
        {
            entity.HasKey(e => e.IdPais).HasName("PK__Paises__FC850A7BC3DE2F67");

            entity.HasIndex(e => e.Nombre, "UQ__Paises__75E3EFCF9FCF315E").IsUnique();

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<Paise> entity);
    }
}
