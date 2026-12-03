using ITSM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITSM.Infrastructure.Persistence.Configurations;

public class IncidenciaConfiguration : IEntityTypeConfiguration<Incidencia>
{
    public void Configure(EntityTypeBuilder<Incidencia> builder)
    {
        builder.ToTable("Incidencias");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Codigo)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(i => i.Codigo)
            .IsUnique();

        builder.Property(i => i.Titulo)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(i => i.Descripcion)
            .HasColumnType("text")
            .IsRequired();

        builder.Property(i => i.Tipo)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(i => i.Prioridad)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(i => i.Estado)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(i => i.FechaCreacion)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(i => i.FechaAsignacion)
            .HasColumnType("timestamp with time zone");

        builder.Property(i => i.FechaAtencion)
            .HasColumnType("timestamp with time zone");

        builder.Property(i => i.FechaResolucion)
            .HasColumnType("timestamp with time zone");

        builder.Property(i => i.FechaCierre)
            .HasColumnType("timestamp with time zone");

        builder.Property(i => i.Solucion)
            .HasColumnType("text");

        builder.HasOne(i => i.Solicitante)
            .WithMany()
            .HasForeignKey(i => i.SolicitanteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Tecnico)
            .WithMany()
            .HasForeignKey(i => i.TecnicoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Categoria)
            .WithMany()
            .HasForeignKey(i => i.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Activo)
            .WithMany()
            .HasForeignKey(i => i.ActivoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}