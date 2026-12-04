using ITSM.Application.DTOs.Activos;
using ITSM.Application.Interfaces;
using ITSM.Domain.Entities;

namespace ITSM.Application.Services;

public class ActivoService : IActivoService
{
    private readonly IActivoRepository _repository;

    private static readonly string[] EstadosPermitidos =
    {
        "Disponible",
        "Asignado",
        "En mantenimiento",
        "En reparación",
        "Retirado"
    };

    public ActivoService(IActivoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ActivoRespuestaDto> CrearAsync(CrearActivoDto dto)
    {
        ValidarDatosObligatorios(
            dto.CodigoInventario, dto.Tipo, dto.Marca, dto.Modelo);

        var codigo = dto.CodigoInventario.Trim();

        if (await _repository.ExisteCodigoInventarioAsync(codigo))
            throw new ArgumentException(
                "El código de inventario ya se encuentra registrado.");

        if (dto.UsuarioResponsableId.HasValue &&
            !await _repository.ExisteUsuarioActivoAsync(dto.UsuarioResponsableId.Value))
        {
            throw new ArgumentException(
                "El usuario responsable no existe o está inactivo.");
        }

        var activo = new Activo
        {
            CodigoInventario = codigo,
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
            throw new ArgumentException(
                "El identificador debe ser mayor que cero.");

        var activo = await _repository.ObtenerPorIdAsync(id);

        return activo is null
            ? null
            : MapearActivo(activo, activo.UsuarioResponsable?.Nombre);
    }

    public async Task<ActivoRespuestaDto?> ActualizarAsync(
        int id,
        ActualizarActivoDto dto)
    {
        if (id <= 0)
            throw new ArgumentException(
                "El identificador debe ser mayor que cero.");

        ValidarDatosObligatorios(
            dto.CodigoInventario, dto.Tipo, dto.Marca, dto.Modelo);

        await ValidarUsuarioAsync(dto.UsuarioId);

        if (dto.UsuarioResponsableId.HasValue)
            await ValidarUsuarioAsync(dto.UsuarioResponsableId.Value);

        var activo = await _repository.ObtenerPorIdParaActualizarAsync(id);

        if (activo is null)
            return null;

        var codigo = dto.CodigoInventario.Trim();

        if (await _repository.ExisteCodigoInventarioAsync(codigo, id))
            throw new ArgumentException(
                "El código de inventario ya pertenece a otro activo.");

        var cambios = new List<HistorialActivo>();
        var fecha = DateTime.UtcNow;

        RegistrarCambio(cambios, activo, dto.UsuarioId,
            "CodigoInventario", activo.CodigoInventario, codigo, dto.Comentario, fecha);
        RegistrarCambio(cambios, activo, dto.UsuarioId,
            "Tipo", activo.Tipo, dto.Tipo.Trim(), dto.Comentario, fecha);
        RegistrarCambio(cambios, activo, dto.UsuarioId,
            "Marca", activo.Marca, dto.Marca.Trim(), dto.Comentario, fecha);
        RegistrarCambio(cambios, activo, dto.UsuarioId,
            "Modelo", activo.Modelo, dto.Modelo.Trim(), dto.Comentario, fecha);
        RegistrarCambio(cambios, activo, dto.UsuarioId,
            "NumeroSerie", activo.NumeroSerie, dto.NumeroSerie?.Trim(), dto.Comentario, fecha);
        RegistrarCambio(cambios, activo, dto.UsuarioId,
            "Caracteristicas", activo.Caracteristicas, dto.Caracteristicas?.Trim(), dto.Comentario, fecha);
        RegistrarCambio(cambios, activo, dto.UsuarioId,
            "Ubicacion", activo.Ubicacion, dto.Ubicacion?.Trim(), dto.Comentario, fecha);
        RegistrarCambio(cambios, activo, dto.UsuarioId,
            "UsuarioResponsableId",
            activo.UsuarioResponsableId?.ToString(),
            dto.UsuarioResponsableId?.ToString(),
            dto.Comentario, fecha);

        activo.CodigoInventario = codigo;
        activo.Tipo = dto.Tipo.Trim();
        activo.Marca = dto.Marca.Trim();
        activo.Modelo = dto.Modelo.Trim();
        activo.NumeroSerie = dto.NumeroSerie?.Trim();
        activo.Caracteristicas = dto.Caracteristicas?.Trim();
        activo.Ubicacion = dto.Ubicacion?.Trim();
        activo.UsuarioResponsableId = dto.UsuarioResponsableId;

        if (cambios.Count > 0)
            await _repository.ActualizarConHistorialAsync(activo, cambios);

        var actualizado = await _repository.ObtenerPorIdAsync(id);
        return actualizado is null
            ? null
            : MapearActivo(actualizado, actualizado.UsuarioResponsable?.Nombre);
    }

    public async Task<ActivoRespuestaDto?> CambiarEstadoAsync(
        int id,
        ActualizarEstadoActivoDto dto)
    {
        if (id <= 0)
            throw new ArgumentException(
                "El identificador debe ser mayor que cero.");

        await ValidarUsuarioAsync(dto.UsuarioId);

        var nuevoEstado = EstadosPermitidos.FirstOrDefault(e =>
            e.Equals(dto.Estado?.Trim(), StringComparison.OrdinalIgnoreCase));

        if (nuevoEstado is null)
            throw new ArgumentException(
                "El estado debe ser Disponible, Asignado, En mantenimiento, En reparación o Retirado.");

        var activo = await _repository.ObtenerPorIdParaActualizarAsync(id);

        if (activo is null)
            return null;

        if (activo.Estado == nuevoEstado)
            throw new ArgumentException(
                "El activo ya se encuentra en ese estado.");

        var anterior = activo.Estado;
        activo.Estado = nuevoEstado;

        var historial = new[]
        {
            new HistorialActivo
            {
                ActivoId = activo.Id,
                UsuarioId = dto.UsuarioId,
                CampoModificado = "Estado",
                ValorAnterior = anterior,
                ValorNuevo = nuevoEstado,
                Comentario = dto.Comentario?.Trim(),
                FechaRegistro = DateTime.UtcNow
            }
        };

        await _repository.ActualizarConHistorialAsync(activo, historial);

        var actualizado = await _repository.ObtenerPorIdAsync(id);
        return actualizado is null
            ? null
            : MapearActivo(actualizado, actualizado.UsuarioResponsable?.Nombre);
    }

    public async Task<IEnumerable<HistorialActivoRespuestaDto>>
        ObtenerHistorialAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException(
                "El identificador debe ser mayor que cero.");

        var activo = await _repository.ObtenerPorIdAsync(id);

        if (activo is null)
            throw new ArgumentException("El activo no existe.");

        var historial = await _repository.ObtenerHistorialAsync(id);

        return historial.Select(h => new HistorialActivoRespuestaDto
        {
            Id = h.Id,
            ActivoId = h.ActivoId,
            NombreUsuario = $"{h.Usuario.Nombre} {h.Usuario.Apellido}",
            CampoModificado = h.CampoModificado,
            ValorAnterior = h.ValorAnterior,
            ValorNuevo = h.ValorNuevo,
            Comentario = h.Comentario,
            FechaRegistro = h.FechaRegistro
        });
    }

    private async Task ValidarUsuarioAsync(int usuarioId)
    {
        if (usuarioId <= 0 ||
            !await _repository.ExisteUsuarioActivoAsync(usuarioId))
        {
            throw new ArgumentException(
                "El usuario indicado no existe o está inactivo.");
        }
    }

    private static void ValidarDatosObligatorios(
        string codigo, string tipo, string marca, string modelo)
    {
        if (string.IsNullOrWhiteSpace(codigo) ||
            string.IsNullOrWhiteSpace(tipo) ||
            string.IsNullOrWhiteSpace(marca) ||
            string.IsNullOrWhiteSpace(modelo))
        {
            throw new ArgumentException(
                "Código, tipo, marca y modelo son obligatorios.");
        }

        if (codigo.Trim().Length > 50 ||
            tipo.Trim().Length > 50 ||
            marca.Trim().Length > 100 ||
            modelo.Trim().Length > 100)
        {
            throw new ArgumentException(
                "Uno o más campos superan la longitud permitida.");
        }
    }

    private static void RegistrarCambio(
        ICollection<HistorialActivo> historial,
        Activo activo,
        int usuarioId,
        string campo,
        string? anterior,
        string? nuevo,
        string? comentario,
        DateTime fecha)
    {
        if (anterior == nuevo)
            return;

        historial.Add(new HistorialActivo
        {
            ActivoId = activo.Id,
            UsuarioId = usuarioId,
            CampoModificado = campo,
            ValorAnterior = anterior,
            ValorNuevo = nuevo,
            Comentario = comentario?.Trim(),
            FechaRegistro = fecha
        });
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
