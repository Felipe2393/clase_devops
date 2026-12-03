namespace ITSM.Domain.Entities;

public class Incidencia
{
    public int Id { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Prioridad { get; set; } = string.Empty;

    public string Estado { get; set; } = "Abierto";

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public DateTime? FechaAsignacion { get; set; }

    public DateTime? FechaAtencion { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public DateTime? FechaCierre { get; set; }

    public string? Solucion { get; set; }

    public int SolicitanteId { get; set; }

    public Usuario Solicitante { get; set; } = null!;

    public int? TecnicoId { get; set; }

    public Usuario? Tecnico { get; set; }

    public int CategoriaId { get; set; }

    public Categoria Categoria { get; set; } = null!;

    public int? ActivoId { get; set; }

    public Activo? Activo { get; set; }
}