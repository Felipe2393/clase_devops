
namespace ITSM.Application.DTOs.Incidencias;

public class HistorialIncidenciaRespuestaDto
{
    public int Id { get; set; }

    public int IncidenciaId { get; set; }

    public string NombreUsuario { get; set; } = string.Empty;

    public string Accion { get; set; } = string.Empty;

    public string? Comentario { get; set; }

    public string? EstadoAnterior { get; set; }

    public string? EstadoNuevo { get; set; }

    public DateTime FechaRegistro { get; set; }
}
