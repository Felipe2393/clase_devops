using ITSM.Application.Interfaces;
using ITSM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ITSM.Infrastructure.Persistence.Repositories;

public class ActivoRepository : IActivoRepository
{
    private readonly ITSMDbContext _context;

    public ActivoRepository(ITSMDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExisteCodigoInventarioAsync(
        string codigoInventario,
        int? excluirId = null)
    {
        return await _context.Activos.AnyAsync(a =>
            a.CodigoInventario == codigoInventario &&
            (!excluirId.HasValue || a.Id != excluirId.Value));
    }

    public async Task<bool> ExisteUsuarioActivoAsync(int usuarioId)
    {
        return await _context.Usuarios.AnyAsync(u =>
            u.Id == usuarioId && u.Activo);
    }

    public async Task AgregarAsync(Activo activo)
    {
        await _context.Activos.AddAsync(activo);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Activo>> ObtenerTodosAsync()
    {
        return await _context.Activos
            .AsNoTracking()
            .Include(a => a.UsuarioResponsable)
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<Activo?> ObtenerPorIdAsync(int id)
    {
        return await _context.Activos
            .AsNoTracking()
            .Include(a => a.UsuarioResponsable)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Activo?> ObtenerPorIdParaActualizarAsync(int id)
    {
        return await _context.Activos
            .Include(a => a.UsuarioResponsable)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task ActualizarConHistorialAsync(
        Activo activo,
        IEnumerable<HistorialActivo> historial)
    {
        _context.Activos.Update(activo);
        await _context.HistorialActivos.AddRangeAsync(historial);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<HistorialActivo>> ObtenerHistorialAsync(
        int activoId)
    {
        return await _context.HistorialActivos
            .AsNoTracking()
            .Include(h => h.Usuario)
            .Where(h => h.ActivoId == activoId)
            .OrderByDescending(h => h.FechaRegistro)
            .ToListAsync();
    }
}
