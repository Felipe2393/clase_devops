using ITSM.Application.DTOs.Activos;
using ITSM.Application.DTOs.Mantenimientos;
using ITSM.Application.Interfaces;
using ITSM.Domain.Entities;

namespace ITSM.Application.Services;

public class MantenimientoService : IMantenimientoService
{
    private readonly IMantenimientoRepository _repository;
    private readonly IActivoService _activoService;

    private static readonly string[] EstadosPermitidos =
    {
        "Pendiente",
        "En proceso",
        "Realizado",
        "Cancelado"
    };

    private static readonly string[] TiposPermitidos =
    {
        "Preventivo",
        "Correctivo"
    };

    public MantenimientoService(
        IMantenimientoRepository repository,
        IActivoService activoService)
    {
        _repository = repository;
        _activoService = activoService;
    }

    public async Task<MantenimientoRespuestaDto> CrearAsync(
        CrearMantenimientoDto dto)
    {
        if (dto.ActivoId <= 0 ||
            !await _repository.ExisteActivoAsync(dto.ActivoId))
        {
            throw new ArgumentException("El activo indicado no existe.");
        }

        if (string.IsNullOrWhiteSpace(dto.Tipo) ||
            !TiposPermitidos.Contains(
                dto.Tipo.Trim(),
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "El tipo debe ser Preventivo o Correctivo.");
        }

        if (string.IsNullOrWhiteSpace(dto.Descripcion))
        {
            throw new ArgumentException(
                "La descripción del mantenimiento es obligatoria.");
        }

        if (dto.FechaProgramada == default)
        {
            throw new ArgumentException(
                "La fecha programada es obligatoria.");
        }

        var mantenimiento = new Mantenimiento
        {
            ActivoId = dto.ActivoId,
            Tipo = dto.Tipo.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            FechaProgramada = DateTime.SpecifyKind(
                dto.FechaProgramada.AddHours(5),
                DateTimeKind.Utc),
            Estado = "Pendiente",
            Responsable = dto.Responsable?.Trim(),
            Observaciones = dto.Observaciones?.Trim()
        };

        await _repository.AgregarAsync(mantenimiento);

        var registrado = await _repository.ObtenerPorIdAsync(
            mantenimiento.Id);

        return Mapear(registrado!);
    }

    public async Task<IEnumerable<MantenimientoRespuestaDto>>
        ObtenerTodosAsync()
    {
        var mantenimientos = await _repository.ObtenerTodosAsync();
        return mantenimientos.Select(Mapear);
    }

    public async Task<MantenimientoRespuestaDto?> ObtenerPorIdAsync(int id)
    {
        if (id <= 0)
            return null;

        var mantenimiento = await _repository.ObtenerPorIdAsync(id);

        return mantenimiento is null ? null : Mapear(mantenimiento);
    }

    public async Task<MantenimientoRespuestaDto?> ActualizarAsync(
        int id,
        ActualizarMantenimientoDto dto)
    {
        var mantenimiento = await _repository.ObtenerPorIdAsync(id);

        if (mantenimiento is null)
            return null;

        if (dto.UsuarioId <= 0)
        {
            throw new ArgumentException(
                "Debe indicar el usuario que realiza la operación.");
        }

        if (string.IsNullOrWhiteSpace(dto.Estado) ||
            !EstadosPermitidos.Contains(
                dto.Estado.Trim(),
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "El estado debe ser Pendiente, En proceso, Realizado o Cancelado.");
        }

        var estado = EstadosPermitidos.First(
            e => e.Equals(
                dto.Estado.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (estado == "Realizado" && !dto.FechaRealizacion.HasValue)
        {
            throw new ArgumentException(
                "Debe indicar la fecha de realización al completar el mantenimiento.");
        }

        if (dto.FechaRealizacion.HasValue &&
            dto.FechaRealizacion.Value == default)
        {
            throw new ArgumentException(
                "La fecha de realización no es válida.");
        }

        var activo = await _activoService.ObtenerPorIdAsync(
            mantenimiento.ActivoId);

        if (activo is null)
        {
            throw new ArgumentException(
                "El activo asociado al mantenimiento no existe.");
        }

        // Al iniciar el mantenimiento, el activo debe estar disponible
        // o encontrarse ya en mantenimiento.
        if (estado == "En proceso")
        {
            if (activo.Estado == "Disponible")
            {
                await CambiarEstadoActivoAsync(
                    mantenimiento.ActivoId,
                    "En mantenimiento",
                    dto.UsuarioId,
                    $"Inicio del mantenimiento #{id}: {dto.Observaciones}");
            }
            else if (activo.Estado != "En mantenimiento")
            {
                throw new ArgumentException(
                    $"No se puede iniciar el mantenimiento porque el activo está en estado '{activo.Estado}'.");
            }
        }

        // Al finalizar, el activo debe estar en mantenimiento
        // o ya estar disponible.
        if (estado == "Realizado")
        {
            if (activo.Estado == "En mantenimiento")
            {
                await CambiarEstadoActivoAsync(
                    mantenimiento.ActivoId,
                    "Disponible",
                    dto.UsuarioId,
                    $"Finalización del mantenimiento #{id}: {dto.Observaciones}");
            }
            else if (activo.Estado != "Disponible")
            {
                throw new ArgumentException(
                    $"No se puede finalizar el mantenimiento porque el activo está en estado '{activo.Estado}'.");
            }
        }

        mantenimiento.Estado = estado;
        mantenimiento.FechaRealizacion =
            estado == "Realizado" && dto.FechaRealizacion.HasValue
                ? DateTime.SpecifyKind(
                    dto.FechaRealizacion.Value.AddHours(5),
                    DateTimeKind.Utc)
                : null;

        mantenimiento.Responsable = dto.Responsable?.Trim();
        mantenimiento.Observaciones = dto.Observaciones?.Trim();

        await _repository.ActualizarAsync(mantenimiento);

        return Mapear(mantenimiento);
    }

    private async Task CambiarEstadoActivoAsync(
        int activoId,
        string estado,
        int usuarioId,
        string comentario)
    {
        var resultado = await _activoService.CambiarEstadoAsync(
            activoId,
            new ActualizarEstadoActivoDto
            {
                Estado = estado,
                UsuarioId = usuarioId,
                Comentario = comentario
            });

        if (resultado is null)
        {
            throw new ArgumentException(
                "No fue posible actualizar el estado del activo.");
        }
    }

    private static MantenimientoRespuestaDto Mapear(
        Mantenimiento mantenimiento)
    {
        return new MantenimientoRespuestaDto
        {
            Id = mantenimiento.Id,
            ActivoId = mantenimiento.ActivoId,
            CodigoInventario =
                mantenimiento.Activo?.CodigoInventario ?? string.Empty,
            Tipo = mantenimiento.Tipo,
            Descripcion = mantenimiento.Descripcion,
            FechaProgramada = mantenimiento.FechaProgramada,
            FechaRealizacion = mantenimiento.FechaRealizacion,
            Estado = mantenimiento.Estado,
            Responsable = mantenimiento.Responsable,
            Observaciones = mantenimiento.Observaciones
        };
    }
}
