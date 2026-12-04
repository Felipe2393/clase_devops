namespace ITSM.Application.DTOs.Activos;

public class ActualizarEstadoActivoDto
{
    public string Estado { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string? Comentario { get; set; }
}
