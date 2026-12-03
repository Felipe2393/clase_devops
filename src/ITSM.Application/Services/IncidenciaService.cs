
using ITSM.Application.DTOs.Incidencias;
using ITSM.Application.Interfaces;
using ITSM.Domain.Entities;

namespace ITSM.Application.Services;

public class IncidenciaService : IIncidenciaService
{
    private readonly IIncidenciaRepository _incidenciaRepository;

    public IncidenciaService(IIncidenciaRepository incidenciaRepository)
    {
        _incidenciaRepository = incidenciaRepository;
    }

    public async Task<IncidenciaRespuestaDto> CrearAsync(
        CrearIncidenciaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Titulo))
            throw new ArgumentException("El título es obligatorio.");

        if (dto.Titulo.Trim().Length > 150)
            throw new ArgumentException("El título no puede superar los 150 caracteres.");

        if (string.IsNullOrWhiteSpace(dto.Descripcion))
            throw new ArgumentException("La descripción es obligatoria.");

        if (string.IsNullOrWhiteSpace(dto.Tipo))
            throw new ArgumentException("El tipo de incidencia es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Prioridad))
            throw new ArgumentException("La prioridad es obligatoria.");

        var tiposPermitidos = new[] { "Incidencia", "Solicitud" };
        var prioridadesPermitidas = new[] { "Baja", "Media", "Alta", "Crítica" };

        var tipo = dto.Tipo.Trim();
        var prioridad = dto.Prioridad.Trim();

        if (!tiposPermitidos.Contains(tipo, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("El tipo debe ser Incidencia o Solicitud.");

        if (!prioridadesPermitidas.Contains(prioridad, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("La prioridad debe ser Baja, Media, Alta o Crítica.");

        if (!await _incidenciaRepository.ExisteUsuarioActivoAsync(dto.SolicitanteId))
            throw new ArgumentException("El solicitante no existe o está inactivo.");

        if (!await _incidenciaRepository.ExisteCategoriaActivaAsync(dto.CategoriaId))
            throw new ArgumentException("La categoría no existe o está inactiva.");

        if (dto.ActivoId.HasValue &&
            !await _incidenciaRepository.ExisteActivoAsync(dto.ActivoId.Value))
            throw new ArgumentException("El activo especificado no existe.");

        var incidencia = new Incidencia
        {
            Codigo = $"INC-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            Titulo = dto.Titulo.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            Tipo = tiposPermitidos.First(t =>
                t.Equals(tipo, StringComparison.OrdinalIgnoreCase)),
            Prioridad = prioridadesPermitidas.First(p =>
                p.Equals(prioridad, StringComparison.OrdinalIgnoreCase)),
            Estado = "Abierto",
            FechaCreacion = DateTime.UtcNow,
            SolicitanteId = dto.SolicitanteId,
            CategoriaId = dto.CategoriaId,
            ActivoId = dto.ActivoId
        };

        await _incidenciaRepository.AgregarAsync(incidencia);

        var incidenciaRegistrada =
            await _incidenciaRepository.ObtenerPorIdAsync(incidencia.Id);

        if (incidenciaRegistrada is null)
            throw new InvalidOperationException("No se pudo recuperar la incidencia registrada.");

        return MapearIncidencia(incidenciaRegistrada);
    }

    public async Task<IEnumerable<IncidenciaRespuestaDto>> ObtenerTodasAsync()
    {
        var incidencias = await _incidenciaRepository.ObtenerTodasAsync();

        return incidencias.Select(MapearIncidencia);
    }

    public async Task<IncidenciaRespuestaDto?> ObtenerPorIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El identificador debe ser mayor que cero.");

        var incidencia = await _incidenciaRepository.ObtenerPorIdAsync(id);

        return incidencia is null ? null : MapearIncidencia(incidencia);
    }

    public async Task<IncidenciaRespuestaDto?> AsignarTecnicoAsync(
        int incidenciaId,
        AsignarTecnicoDto dto)
    {
        if (incidenciaId <= 0)
            throw new ArgumentException("El identificador debe ser mayor que cero.");

        if (dto.TecnicoId <= 0)
            throw new ArgumentException("Debe seleccionar un técnico válido.");

        var incidencia =
            await _incidenciaRepository.ObtenerPorIdAsync(incidenciaId);

        if (incidencia is null)
            return null;

        if (!await _incidenciaRepository.EsTecnicoActivoAsync(dto.TecnicoId))
            throw new ArgumentException("El usuario no existe, está inactivo o no tiene el rol Técnico.");

        incidencia.TecnicoId = dto.TecnicoId;
        incidencia.FechaAsignacion = DateTime.UtcNow;
        incidencia.Estado = "Asignado";

        await _incidenciaRepository.ActualizarAsync(incidencia);

        var incidenciaActualizada =
            await _incidenciaRepository.ObtenerPorIdAsync(incidenciaId);

        if (incidenciaActualizada is null)
            throw new InvalidOperationException("No se pudo recuperar la incidencia actualizada.");

        return MapearIncidencia(incidenciaActualizada);
    }

    public async Task<IncidenciaRespuestaDto?> CambiarEstadoAsync(
        int incidenciaId,
        ActualizarEstadoIncidenciaDto dto)
    {
        if (incidenciaId <= 0)
            throw new ArgumentException("El identificador debe ser mayor que cero.");

        if (dto.UsuarioId <= 0)
            throw new ArgumentException("Debe indicar un usuario válido.");

        if (!await _incidenciaRepository.ExisteUsuarioActivoAsync(dto.UsuarioId))
            throw new ArgumentException("El usuario no existe o está inactivo.");

        var estadosPermitidos = new[]
        {
            "En proceso",
            "Resuelto",
            "Cerrado"
        };

        var nuevoEstado = estadosPermitidos.FirstOrDefault(e =>
            e.Equals(dto.Estado?.Trim(), StringComparison.OrdinalIgnoreCase));

        if (nuevoEstado is null)
            throw new ArgumentException("El estado debe ser En proceso, Resuelto o Cerrado.");

        var incidencia =
            await _incidenciaRepository.ObtenerPorIdAsync(incidenciaId);

        if (incidencia is null)
            return null;

        var estadoAnterior = incidencia.Estado;

        if (nuevoEstado == "En proceso" && estadoAnterior != "Asignado")
            throw new ArgumentException("Solo se puede iniciar la atención de una incidencia asignada.");

        if (nuevoEstado == "Resuelto" && estadoAnterior != "En proceso")
            throw new ArgumentException("Solo se puede resolver una incidencia en proceso.");

        if (nuevoEstado == "Cerrado" && estadoAnterior != "Resuelto")
            throw new ArgumentException("Solo se puede cerrar una incidencia resuelta.");

        if (nuevoEstado == "Resuelto" && string.IsNullOrWhiteSpace(dto.Solucion))
            throw new ArgumentException("Debe registrar la solución de la incidencia.");

        var fechaActual = DateTime.UtcNow;

        incidencia.Estado = nuevoEstado;

        if (nuevoEstado == "En proceso")
            incidencia.FechaAtencion = fechaActual;

        if (nuevoEstado == "Resuelto")
        {
            incidencia.FechaResolucion = fechaActual;
            incidencia.Solucion = dto.Solucion!.Trim();
        }

        if (nuevoEstado == "Cerrado")
            incidencia.FechaCierre = fechaActual;

        await _incidenciaRepository.ActualizarAsync(incidencia);

        var historial = new HistorialIncidencia
        {
            IncidenciaId = incidenciaId,
            UsuarioId = dto.UsuarioId,
            Accion = "Cambio de estado",
            Comentario = dto.Comentario,
            EstadoAnterior = estadoAnterior,
            EstadoNuevo = nuevoEstado,
            FechaRegistro = fechaActual
        };

        await _incidenciaRepository.AgregarHistorialAsync(historial);

        var incidenciaActualizada =
            await _incidenciaRepository.ObtenerPorIdAsync(incidenciaId);

        if (incidenciaActualizada is null)
            throw new InvalidOperationException("No se pudo recuperar la incidencia actualizada.");

        return MapearIncidencia(incidenciaActualizada);
    }

    public async Task<IEnumerable<HistorialIncidenciaRespuestaDto>> ObtenerHistorialAsync(
    int incidenciaId)
{
    if (incidenciaId <= 0)
        throw new ArgumentException("El identificador debe ser mayor que cero.");

    var incidencia = await _incidenciaRepository.ObtenerPorIdAsync(incidenciaId);

    if (incidencia is null)
        throw new ArgumentException("La incidencia no existe.");

    var historial = await _incidenciaRepository.ObtenerHistorialAsync(incidenciaId);

    return historial.Select(h => new HistorialIncidenciaRespuestaDto
    {
        Id = h.Id,
        IncidenciaId = h.IncidenciaId,
        NombreUsuario = $"{h.Usuario.Nombre} {h.Usuario.Apellido}",
        Accion = h.Accion,
        Comentario = h.Comentario,
        EstadoAnterior = h.EstadoAnterior,
        EstadoNuevo = h.EstadoNuevo,
        FechaRegistro = h.FechaRegistro
    });
}

    private static IncidenciaRespuestaDto MapearIncidencia(Incidencia incidencia)
    {
        return new IncidenciaRespuestaDto
        {
            Id = incidencia.Id,
            Codigo = incidencia.Codigo,
            Titulo = incidencia.Titulo,
            Descripcion = incidencia.Descripcion,
            Tipo = incidencia.Tipo,
            Prioridad = incidencia.Prioridad,
            Estado = incidencia.Estado,
            FechaCreacion = incidencia.FechaCreacion,
            FechaAsignacion = incidencia.FechaAsignacion,
            FechaAtencion = incidencia.FechaAtencion,
            FechaResolucion = incidencia.FechaResolucion,
            FechaCierre = incidencia.FechaCierre,
            Solucion = incidencia.Solucion,
            SolicitanteId = incidencia.SolicitanteId,
            NombreSolicitante = $"{incidencia.Solicitante.Nombre} {incidencia.Solicitante.Apellido}",
            TecnicoId = incidencia.TecnicoId,
            NombreTecnico = incidencia.Tecnico is null
                ? null
                : $"{incidencia.Tecnico.Nombre} {incidencia.Tecnico.Apellido}",
            CategoriaId = incidencia.CategoriaId,
            NombreCategoria = incidencia.Categoria.Nombre,
            ActivoId = incidencia.ActivoId
        };
    }
}
