
using ITSM.Domain.Entities;

namespace ITSM.Application.Interfaces;

public interface ICategoriaRepository
{
    Task<bool> ExisteNombreAsync(string nombre);

    Task AgregarAsync(Categoria categoria);

    Task<IEnumerable<Categoria>> ObtenerTodasAsync();

    Task<Categoria?> ObtenerPorIdAsync(int id);
}
