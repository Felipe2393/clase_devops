using ITSM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITSM.Infrastructure.Persistence.Configurations;

public class MantenimientoConfiguration : IEntityTypeConfiguration<Mantenimiento>
{
    public void Configure(EntityTypeBuilder<Mantenimiento> builder)
    {
        builder.ToTable("Mantenimientos");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Tipo)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(m => m.Descripcion)
            .HasColumnType("text")
            .IsRequired();

        builder.Property(m => m.FechaProgramada)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(m => m.FechaRealizacion)
            .HasColumnType("timestamp with time zone");

        builder.Property(m => m.Estado)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(m => m.Responsable)
            .HasMaxLength(150);

        builder.Property(m => m.Observaciones)
            .HasColumnType("text");

        builder.HasOne(m => m.Activo)
            .WithMany()
            .HasForeignKey(m => m.ActivoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}