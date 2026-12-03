using ITSM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITSM.Infrastructure.Persistence.Configurations;

public class HistorialActivoConfiguration : IEntityTypeConfiguration<HistorialActivo>
{
    public void Configure(EntityTypeBuilder<HistorialActivo> builder)
    {
        builder.ToTable("HistorialActivos");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.CampoModificado)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(h => h.ValorAnterior)
            .HasMaxLength(500);

        builder.Property(h => h.ValorNuevo)
            .HasMaxLength(500);

        builder.Property(h => h.Comentario)
            .HasMaxLength(500);

        builder.Property(h => h.FechaRegistro)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.HasOne(h => h.Activo)
            .WithMany()
            .HasForeignKey(h => h.ActivoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(h => h.Usuario)
            .WithMany()
            .HasForeignKey(h => h.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}