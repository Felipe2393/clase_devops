
using ITSM.Domain.Entities;

namespace ITSM.Application.Interfaces;

public interface IMantenimientoRepository
{
    Task<bool> ExisteActivoAsync(int activoId);

    Task AgregarAsync(Mantenimiento mantenimiento);

    Task<IEnumerable<Mantenimiento>> ObtenerTodosAsync();

    Task<Mantenimiento?> ObtenerPorIdAsync(int id);

    Task ActualizarAsync(Mantenimiento mantenimiento);
}
