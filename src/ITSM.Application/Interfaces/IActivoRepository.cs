using ITSM.Domain.Entities;

namespace ITSM.Application.Interfaces;

public interface IActivoRepository
{
    Task<bool> ExisteCodigoInventarioAsync(string codigoInventario, int? excluirId = null);
    Task<bool> ExisteUsuarioActivoAsync(int usuarioId);
    Task AgregarAsync(Activo activo);
    Task<IEnumerable<Activo>> ObtenerTodosAsync();
    Task<Activo?> ObtenerPorIdAsync(int id);
    Task<Activo?> ObtenerPorIdParaActualizarAsync(int id);
    Task ActualizarConHistorialAsync(Activo activo, IEnumerable<HistorialActivo> historial);
    Task<IEnumerable<HistorialActivo>> ObtenerHistorialAsync(int activoId);
}
