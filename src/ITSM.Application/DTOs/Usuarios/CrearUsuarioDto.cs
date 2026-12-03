namespace ITSM.Application.DTOs.Usuarios;

public class CrearUsuarioDto
{
    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public int RolId { get; set; }
}