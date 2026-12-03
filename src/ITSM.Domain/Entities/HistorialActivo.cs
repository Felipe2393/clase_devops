namespace ITSM.Domain.Entities;

public class HistorialActivo
{
    public int Id { get; set; }

    public int ActivoId { get; set; }

    public Activo Activo { get; set; } = null!;

    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public string CampoModificado { get; set; } = string.Empty;

    public string? ValorAnterior { get; set; }

    public string? ValorNuevo { get; set; }

    public string? Comentario { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}