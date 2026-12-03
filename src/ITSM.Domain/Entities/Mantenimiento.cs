namespace ITSM.Domain.Entities;

public class Mantenimiento
{
    public int Id { get; set; }

    public int ActivoId { get; set; }

    public Activo Activo { get; set; } = null!;

    public string Tipo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public DateTime FechaProgramada { get; set; }

    public DateTime? FechaRealizacion { get; set; }

    public string Estado { get; set; } = "Pendiente";

    public string? Responsable { get; set; }

    public string? Observaciones { get; set; }
}