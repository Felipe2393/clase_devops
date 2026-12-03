
using ITSM.Application.DTOs.Categorias;

namespace ITSM.Application.Interfaces;

public interface ICategoriaService
{
    Task<CategoriaRespuestaDto> CrearAsync(CrearCategoriaDto dto);

    Task<IEnumerable<CategoriaRespuestaDto>> ObtenerTodasAsync();

    Task<CategoriaRespuestaDto?> ObtenerPorIdAsync(int id);
}
