namespace ITSM.Application.DTOs.Activos;

public class ActivoRespuestaDto
{
    public int Id { get; set; }

    public string CodigoInventario { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Marca { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public string? NumeroSerie { get; set; }

    public string? Caracteristicas { get; set; }

    public string? Ubicacion { get; set; }

    public string Estado { get; set; } = string.Empty;

    public int? UsuarioResponsableId { get; set; }

    public string? NombreUsuarioResponsable { get; set; }

    public DateTime FechaRegistro { get; set; }
}