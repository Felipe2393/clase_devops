using ITSM.Domain.Entities;

namespace ITSM.Application.Interfaces;

public interface IIncidenciaRepository
{
    Task<bool> ExisteUsuarioActivoAsync(int usuarioId);

    Task<bool> EsTecnicoActivoAsync(int usuarioId);

    Task<bool> ExisteCategoriaActivaAsync(int categoriaId);

    Task<bool> ExisteActivoAsync(int activoId);

    Task AgregarAsync(Incidencia incidencia);

    Task<IEnumerable<Incidencia>> ObtenerTodasAsync();

    Task<Incidencia?> ObtenerPorIdAsync(int id);

    Task ActualizarAsync(Incidencia incidencia);

    Task AgregarHistorialAsync(HistorialIncidencia historial);

    Task<IEnumerable<HistorialIncidencia>> ObtenerHistorialAsync(int incidenciaId);
}