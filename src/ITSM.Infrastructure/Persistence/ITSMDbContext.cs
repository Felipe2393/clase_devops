using ITSM.Domain.Entities;
using ITSM.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace ITSM.Infrastructure.Persistence;

public class ITSMDbContext : DbContext
{
    public ITSMDbContext(DbContextOptions<ITSMDbContext> options)
        : base(options)
    {
    }

    public DbSet<Rol> Roles => Set<Rol>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Categoria> Categorias => Set<Categoria>();

    public DbSet<Incidencia> Incidencias => Set<Incidencia>();

    public DbSet<HistorialIncidencia> HistorialIncidencias => Set<HistorialIncidencia>();

    public DbSet<Activo> Activos => Set<Activo>();

    public DbSet<Mantenimiento> Mantenimientos => Set<Mantenimiento>();

    public DbSet<HistorialActivo> HistorialActivos => Set<HistorialActivo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new RolConfiguration());
        modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        modelBuilder.ApplyConfiguration(new CategoriaConfiguration());
        modelBuilder.ApplyConfiguration(new IncidenciaConfiguration());
        modelBuilder.ApplyConfiguration(new HistorialIncidenciaConfiguration());
        modelBuilder.ApplyConfiguration(new ActivoConfiguration());
        modelBuilder.ApplyConfiguration(new MantenimientoConfiguration());
        modelBuilder.ApplyConfiguration(new HistorialActivoConfiguration());
    }
}