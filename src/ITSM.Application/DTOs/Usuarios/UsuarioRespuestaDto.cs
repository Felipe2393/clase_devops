namespace ITSM.Application.DTOs.Usuarios;

public class UsuarioRespuestaDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public int RolId { get; set; }

    public string NombreRol { get; set; } = string.Empty;
}