using ITSM.Application.DTOs.Activos;
using ITSM.Application.Interfaces;
using ITSM.Domain.Entities;

namespace ITSM.Application.Services;

public class ActivoService : IActivoService
{
    private readonly IActivoRepository _repository;

    public ActivoService(IActivoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ActivoRespuestaDto> CrearAsync(CrearActivoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CodigoInventario) ||
            string.IsNullOrWhiteSpace(dto.Tipo) ||
            string.IsNullOrWhiteSpace(dto.Marca) ||
            string.IsNullOrWhiteSpace(dto.Modelo))
        {
            throw new ArgumentException(
                "Código, tipo, marca y modelo son obligatorios.");
        }

        if (await _repository.ExisteCodigoInventarioAsync(dto.CodigoInventario))
        {
            throw new ArgumentException(
                "El código de inventario ya se encuentra registrado.");
        }

        if (dto.UsuarioResponsableId.HasValue)
        {
            if (dto.UsuarioResponsableId.Value <= 0 ||
                !await _repository.ExisteUsuarioActivoAsync(
                    dto.UsuarioResponsableId.Value))
            {
                throw new ArgumentException(
                    "El usuario responsable no existe o está inactivo.");
            }
        }

        var activo = new Activo
        {
            CodigoInventario = dto.CodigoInventario.Trim(),
            Tipo = dto.Tipo.Trim(),
            Marca = dto.Marca.Trim(),
            Modelo = dto.Modelo.Trim(),
            NumeroSerie = dto.NumeroSerie?.Trim(),
            Caracteristicas = dto.Caracteristicas?.Trim(),
            Ubicacion = dto.Ubicacion?.Trim(),
            Estado = "Disponible",
            UsuarioResponsableId = dto.UsuarioResponsableId
        };

        await _repository.AgregarAsync(activo);

        return MapearActivo(activo, null);
    }

    public async Task<IEnumerable<ActivoRespuestaDto>> ObtenerTodosAsync()
    {
        var activos = await _repository.ObtenerTodosAsync();

        return activos.Select(a =>
            MapearActivo(a, a.UsuarioResponsable?.Nombre));
    }

    public async Task<ActivoRespuestaDto?> ObtenerPorIdAsync(int id)
    {
        if (id <= 0)
            return null;

        var activo = await _repository.ObtenerPorIdAsync(id);

        if (activo is null)
            return null;

        return MapearActivo(activo, activo.UsuarioResponsable?.Nombre);
    }

    private static ActivoRespuestaDto MapearActivo(
        Activo activo,
        string? nombreUsuarioResponsable)
    {
        return new ActivoRespuestaDto
        {
            Id = activo.Id,
            CodigoInventario = activo.CodigoInventario,
            Tipo = activo.Tipo,
            Marca = activo.Marca,
            Modelo = activo.Modelo,
            NumeroSerie = activo.NumeroSerie,
            Caracteristicas = activo.Caracteristicas,
            Ubicacion = activo.Ubicacion,
            Estado = activo.Estado,
            UsuarioResponsableId = activo.UsuarioResponsableId,
            NombreUsuarioResponsable = nombreUsuarioResponsable,
            FechaRegistro = activo.FechaRegistro
        };
    }
}