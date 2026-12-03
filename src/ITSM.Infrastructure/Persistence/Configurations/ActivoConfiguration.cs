using ITSM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITSM.Infrastructure.Persistence.Configurations;

public class ActivoConfiguration : IEntityTypeConfiguration<Activo>
{
    public void Configure(EntityTypeBuilder<Activo> builder)
    {
        builder.ToTable("Activos");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.CodigoInventario)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(a => a.CodigoInventario)
            .IsUnique();

        builder.Property(a => a.Tipo)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.Marca)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.Modelo)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.NumeroSerie)
            .HasMaxLength(100);

        builder.Property(a => a.Caracteristicas)
            .HasColumnType("text");

        builder.Property(a => a.Ubicacion)
            .HasMaxLength(150);

        builder.Property(a => a.Estado)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(a => a.FechaRegistro)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.HasOne(a => a.UsuarioResponsable)
            .WithMany()
            .HasForeignKey(a => a.UsuarioResponsableId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}