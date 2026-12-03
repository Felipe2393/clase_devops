
using ITSM.Application.DTOs.Mantenimientos;

namespace ITSM.Application.Interfaces;

public interface IMantenimientoService
{
    Task<MantenimientoRespuestaDto> CrearAsync(CrearMantenimientoDto dto);

    Task<IEnumerable<MantenimientoRespuestaDto>> ObtenerTodosAsync();

    Task<MantenimientoRespuestaDto?> ObtenerPorIdAsync(int id);

    Task<MantenimientoRespuestaDto?> ActualizarAsync(
        int id,
        ActualizarMantenimientoDto dto);
}
