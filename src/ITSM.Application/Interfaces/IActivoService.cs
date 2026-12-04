using ITSM.Application.DTOs.Activos;

namespace ITSM.Application.Interfaces;

public interface IActivoService
{
    Task<ActivoRespuestaDto> CrearAsync(CrearActivoDto dto);
    Task<IEnumerable<ActivoRespuestaDto>> ObtenerTodosAsync();
    Task<ActivoRespuestaDto?> ObtenerPorIdAsync(int id);
    Task<ActivoRespuestaDto?> ActualizarAsync(int id, ActualizarActivoDto dto);
    Task<ActivoRespuestaDto?> CambiarEstadoAsync(int id, ActualizarEstadoActivoDto dto);
    Task<IEnumerable<HistorialActivoRespuestaDto>> ObtenerHistorialAsync(int id);
}
