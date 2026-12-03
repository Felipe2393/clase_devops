
namespace ITSM.Application.DTOs.Incidencias;

public class CrearIncidenciaDto
{
    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Prioridad { get; set; } = string.Empty;

    public int SolicitanteId { get; set; }

    public int CategoriaId { get; set; }

    public int? ActivoId { get; set; }
}
