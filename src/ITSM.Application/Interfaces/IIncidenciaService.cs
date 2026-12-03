using ITSM.Application.DTOs.Incidencias;

namespace ITSM.Application.Interfaces;

public interface IIncidenciaService
{
    Task<IncidenciaRespuestaDto> CrearAsync(CrearIncidenciaDto dto);

    Task<IEnumerable<IncidenciaRespuestaDto>> ObtenerTodasAsync();

    Task<IncidenciaRespuestaDto?> ObtenerPorIdAsync(int id);

    Task<IncidenciaRespuestaDto?> AsignarTecnicoAsync(
        int incidenciaId,
        AsignarTecnicoDto dto);

    Task<IncidenciaRespuestaDto?> CambiarEstadoAsync(
        int incidenciaId,
        ActualizarEstadoIncidenciaDto dto);

        Task<IEnumerable<HistorialIncidenciaRespuestaDto>> ObtenerHistorialAsync(int incidenciaId);
}