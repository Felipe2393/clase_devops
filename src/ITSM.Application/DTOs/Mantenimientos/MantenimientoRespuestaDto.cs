
namespace ITSM.Application.DTOs.Mantenimientos;

public class MantenimientoRespuestaDto
{
    public int Id { get; set; }

    public int ActivoId { get; set; }

    public string CodigoInventario { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public DateTime FechaProgramada { get; set; }

    public DateTime? FechaRealizacion { get; set; }

    public string Estado { get; set; } = string.Empty;

    public string? Responsable { get; set; }

    public string? Observaciones { get; set; }
}
