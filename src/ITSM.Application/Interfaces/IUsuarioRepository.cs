using ITSM.Domain.Entities;

namespace ITSM.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<bool> ExisteCorreoAsync(string correo);

    Task<Rol?> ObtenerRolPorIdAsync(int rolId);

    Task AgregarAsync(Usuario usuario);

    Task<IEnumerable<Usuario>> ObtenerTodosAsync();

    Task<Usuario?> ObtenerPorIdAsync(int id);
}