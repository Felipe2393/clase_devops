using ITSM.Domain.Entities;

namespace ITSM.Application.Interfaces;

public interface IActivoRepository
{
    Task<bool> ExisteCodigoInventarioAsync(string codigoInventario);

    Task<bool> ExisteUsuarioActivoAsync(int usuarioId);

    Task AgregarAsync(Activo activo);

    Task<IEnumerable<Activo>> ObtenerTodosAsync();

    Task<Activo?> ObtenerPorIdAsync(int id);
}