namespace ITSM.Application.DTOs.Incidencias;

public class ActualizarEstadoIncidenciaDto
{
    public string Estado { get; set; } = string.Empty;

    public int UsuarioId { get; set; }

    public string? Comentario { get; set; }

    public string? Solucion { get; set; }
}