namespace ITSM.Domain.Entities;

public class Activo
{
    public int Id { get; set; }

    public string CodigoInventario { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Marca { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public string? NumeroSerie { get; set; }

    public string? Caracteristicas { get; set; }

    public string? Ubicacion { get; set; }

    public string Estado { get; set; } = "Disponible";

    public int? UsuarioResponsableId { get; set; }

    public Usuario? UsuarioResponsable { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}