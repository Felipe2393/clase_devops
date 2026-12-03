
namespace ITSM.Application.DTOs.Incidencias;

public class IncidenciaRespuestaDto
{
    public int Id { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Prioridad { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaAsignacion { get; set; }

    public DateTime? FechaAtencion { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public DateTime? FechaCierre { get; set; }

    public string? Solucion { get; set; }

    public int SolicitanteId { get; set; }

    public string NombreSolicitante { get; set; } = string.Empty;

    public int? TecnicoId { get; set; }

    public string? NombreTecnico { get; set; }

    public int CategoriaId { get; set; }

    public string NombreCategoria { get; set; } = string.Empty;

    public int? ActivoId { get; set; }
}
