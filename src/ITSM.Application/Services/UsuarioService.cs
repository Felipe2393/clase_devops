using ITSM.Application.DTOs.Usuarios;
using ITSM.Application.Interfaces;
using ITSM.Domain.Entities;

namespace ITSM.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly PasswordHashService _passwordHashService;

    public UsuarioService(
        IUsuarioRepository usuarioRepository,
        PasswordHashService passwordHashService)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<UsuarioRespuestaDto> CrearAsync(CrearUsuarioDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Apellido))
            throw new ArgumentException("El apellido es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Correo))
            throw new ArgumentException("El correo es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("La contraseña es obligatoria.");

        if (dto.Password.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");

        var correo = dto.Correo.Trim().ToLowerInvariant();

        if (await _usuarioRepository.ExisteCorreoAsync(correo))
            throw new InvalidOperationException("El correo ya está registrado.");

        var rol = await _usuarioRepository.ObtenerRolPorIdAsync(dto.RolId);

        if (rol is null)
            throw new ArgumentException("El rol especificado no existe.");

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            Correo = correo,
            PasswordHash = _passwordHashService.HashPassword(dto.Password),
            Activo = true,
            FechaCreacion = DateTime.UtcNow,
            RolId = dto.RolId
        };

        await _usuarioRepository.AgregarAsync(usuario);

        return MapearUsuario(usuario, rol.Nombre);
    }

    public async Task<IEnumerable<UsuarioRespuestaDto>> ObtenerTodosAsync()
    {
        var usuarios = await _usuarioRepository.ObtenerTodosAsync();

        return usuarios.Select(usuario =>
            MapearUsuario(usuario, usuario.Rol.Nombre));
    }

    public async Task<UsuarioRespuestaDto?> ObtenerPorIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El identificador debe ser mayor que cero.");

        var usuario = await _usuarioRepository.ObtenerPorIdAsync(id);

        if (usuario is null)
            return null;

        return MapearUsuario(usuario, usuario.Rol.Nombre);
    }

    private static UsuarioRespuestaDto MapearUsuario(
        Usuario usuario,
        string nombreRol)
    {
        return new UsuarioRespuestaDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Correo = usuario.Correo,
            Activo = usuario.Activo,
            FechaCreacion = usuario.FechaCreacion,
            RolId = usuario.RolId,
            NombreRol = nombreRol
        };
    }
}