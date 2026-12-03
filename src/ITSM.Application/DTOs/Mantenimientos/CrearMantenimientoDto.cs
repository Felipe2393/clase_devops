
namespace ITSM.Application.DTOs.Mantenimientos;

public class CrearMantenimientoDto
{
    public int ActivoId { get; set; }

    public string Tipo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public DateTime FechaProgramada { get; set; }

    public string? Responsable { get; set; }

    public string? Observaciones { get; set; }
}
