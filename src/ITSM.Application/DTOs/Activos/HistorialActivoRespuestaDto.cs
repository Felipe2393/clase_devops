namespace ITSM.Application.DTOs.Activos;

public class HistorialActivoRespuestaDto
{
    public int Id { get; set; }
    public int ActivoId { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string CampoModificado { get; set; } = string.Empty;
    public string? ValorAnterior { get; set; }
    public string? ValorNuevo { get; set; }
    public string? Comentario { get; set; }
    public DateTime FechaRegistro { get; set; }
}
