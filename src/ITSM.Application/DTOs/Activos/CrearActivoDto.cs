namespace ITSM.Application.DTOs.Activos;

public class CrearActivoDto
{
    public string CodigoInventario { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Marca { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public string? NumeroSerie { get; set; }

    public string? Caracteristicas { get; set; }

    public string? Ubicacion { get; set; }

    public int? UsuarioResponsableId { get; set; }
}