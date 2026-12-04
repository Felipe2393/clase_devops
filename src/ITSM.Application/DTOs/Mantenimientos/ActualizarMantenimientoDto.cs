namespace ITSM.Application.DTOs.Mantenimientos;

public class ActualizarMantenimientoDto
{
    public string Estado { get; set; } = string.Empty;

    public DateTime? FechaRealizacion { get; set; }

    public string? Responsable { get; set; }

    public string? Observaciones { get; set; }

    public int UsuarioId { get; set; }
}
