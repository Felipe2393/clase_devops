namespace ITSM.Domain.Entities;

public class HistorialIncidencia
{
    public int Id { get; set; }

    public int IncidenciaId { get; set; }

    public Incidencia Incidencia { get; set; } = null!;

    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public string Accion { get; set; } = string.Empty;

    public string? Comentario { get; set; }

    public string? EstadoAnterior { get; set; }

    public string? EstadoNuevo { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}