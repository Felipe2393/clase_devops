using ITSM.Application.DTOs.Usuarios;

namespace ITSM.Application.Interfaces;

public interface IUsuarioService
{
    Task<UsuarioRespuestaDto> CrearAsync(CrearUsuarioDto dto);

    Task<IEnumerable<UsuarioRespuestaDto>> ObtenerTodosAsync();

    Task<UsuarioRespuestaDto?> ObtenerPorIdAsync(int id);
}