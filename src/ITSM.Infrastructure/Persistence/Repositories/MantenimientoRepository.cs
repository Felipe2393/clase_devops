
using ITSM.Application.Interfaces;
using ITSM.Domain.Entities;
using ITSM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ITSM.Infrastructure.Persistence.Repositories;

public class MantenimientoRepository : IMantenimientoRepository
{
    private readonly ITSMDbContext _context;

    public MantenimientoRepository(ITSMDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExisteActivoAsync(int activoId)
    {
        return await _context.Activos
            .AnyAsync(a => a.Id == activoId);
    }

    public async Task AgregarAsync(Mantenimiento mantenimiento)
    {
        await _context.Mantenimientos.AddAsync(mantenimiento);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Mantenimiento>> ObtenerTodosAsync()
    {
        return await _context.Mantenimientos
            .AsNoTracking()
            .Include(m => m.Activo)
            .OrderBy(m => m.FechaProgramada)
            .ToListAsync();
    }

    public async Task<Mantenimiento?> ObtenerPorIdAsync(int id)
    {
        return await _context.Mantenimientos
            .Include(m => m.Activo)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task ActualizarAsync(Mantenimiento mantenimiento)
    {
        await _context.SaveChangesAsync();
    }
}
