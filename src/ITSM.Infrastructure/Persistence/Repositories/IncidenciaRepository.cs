
using ITSM.Application.Interfaces;
using ITSM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ITSM.Infrastructure.Persistence.Repositories;

public class IncidenciaRepository : IIncidenciaRepository
{
    private readonly ITSMDbContext _context;

    public IncidenciaRepository(ITSMDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExisteUsuarioActivoAsync(int usuarioId)
    {
        return await _context.Usuarios
            .AnyAsync(u => u.Id == usuarioId && u.Activo);
    }

    public async Task<bool> EsTecnicoActivoAsync(int usuarioId)
    {
        return await _context.Usuarios
            .AnyAsync(u =>
                u.Id == usuarioId &&
                u.Activo &&
                u.Rol.Nombre == "Técnico");
    }

    public async Task<bool> ExisteCategoriaActivaAsync(int categoriaId)
    {
        return await _context.Categorias
            .AnyAsync(c => c.Id == categoriaId && c.Activo);
    }

    public async Task<bool> ExisteActivoAsync(int activoId)
    {
        return await _context.Activos
            .AnyAsync(a => a.Id == activoId);
    }

    public async Task AgregarAsync(Incidencia incidencia)
    {
        await _context.Incidencias.AddAsync(incidencia);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Incidencia>> ObtenerTodasAsync()
    {
        return await _context.Incidencias
            .AsNoTracking()
            .Include(i => i.Solicitante)
            .Include(i => i.Tecnico)
            .Include(i => i.Categoria)
            .Include(i => i.Activo)
            .OrderByDescending(i => i.FechaCreacion)
            .ToListAsync();
    }

    public async Task<Incidencia?> ObtenerPorIdAsync(int id)
    {
        return await _context.Incidencias
            .AsNoTracking()
            .Include(i => i.Solicitante)
            .Include(i => i.Tecnico)
            .Include(i => i.Categoria)
            .Include(i => i.Activo)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task ActualizarAsync(Incidencia incidencia)
    {
        _context.Incidencias.Update(incidencia);
        await _context.SaveChangesAsync();
    }

    public async Task AgregarHistorialAsync(HistorialIncidencia historial)
    {
        await _context.HistorialIncidencias.AddAsync(historial);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<HistorialIncidencia>> ObtenerHistorialAsync(int incidenciaId)
{
    return await _context.HistorialIncidencias
        .AsNoTracking()
        .Include(h => h.Usuario)
        .Where(h => h.IncidenciaId == incidenciaId)
        .OrderByDescending(h => h.FechaRegistro)
        .ToListAsync();
}
}
