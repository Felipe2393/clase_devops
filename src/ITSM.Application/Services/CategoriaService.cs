
using ITSM.Application.DTOs.Categorias;
using ITSM.Application.Interfaces;
using ITSM.Domain.Entities;

namespace ITSM.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public async Task<CategoriaRespuestaDto> CrearAsync(
        CrearCategoriaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre de la categoría es obligatorio.");

        var nombre = dto.Nombre.Trim();

        if (nombre.Length > 100)
            throw new ArgumentException("El nombre no puede superar los 100 caracteres.");

        if (dto.Descripcion?.Length > 250)
            throw new ArgumentException("La descripción no puede superar los 250 caracteres.");

        if (await _categoriaRepository.ExisteNombreAsync(nombre))
            throw new InvalidOperationException("La categoría ya está registrada.");

        var categoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = string.IsNullOrWhiteSpace(dto.Descripcion)
                ? null
                : dto.Descripcion.Trim(),
            Activo = true
        };

        await _categoriaRepository.AgregarAsync(categoria);

        return MapearCategoria(categoria);
    }

    public async Task<IEnumerable<CategoriaRespuestaDto>> ObtenerTodasAsync()
    {
        var categorias = await _categoriaRepository.ObtenerTodasAsync();

        return categorias.Select(MapearCategoria);
    }

    public async Task<CategoriaRespuestaDto?> ObtenerPorIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El identificador debe ser mayor que cero.");

        var categoria = await _categoriaRepository.ObtenerPorIdAsync(id);

        if (categoria is null)
            return null;

        return MapearCategoria(categoria);
    }

    private static CategoriaRespuestaDto MapearCategoria(Categoria categoria)
    {
        return new CategoriaRespuestaDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            Activo = categoria.Activo
        };
    }
}
