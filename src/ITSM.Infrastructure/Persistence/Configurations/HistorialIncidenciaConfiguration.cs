using ITSM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITSM.Infrastructure.Persistence.Configurations;

public class HistorialIncidenciaConfiguration : IEntityTypeConfiguration<HistorialIncidencia>
{
    public void Configure(EntityTypeBuilder<HistorialIncidencia> builder)
    {
        builder.ToTable("HistorialIncidencias");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Accion)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(h => h.Comentario)
            .HasColumnType("text");

        builder.Property(h => h.EstadoAnterior)
            .HasMaxLength(30);

        builder.Property(h => h.EstadoNuevo)
            .HasMaxLength(30);

        builder.Property(h => h.FechaRegistro)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.HasOne(h => h.Incidencia)
            .WithMany()
            .HasForeignKey(h => h.IncidenciaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(h => h.Usuario)
            .WithMany()
            .HasForeignKey(h => h.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}