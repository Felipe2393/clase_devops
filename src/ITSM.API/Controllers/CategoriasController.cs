
using ITSM.Application.DTOs.Categorias;
using ITSM.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ITSM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaRespuestaDto>> Crear(
        [FromBody] CrearCategoriaDto dto)
    {
        try
        {
            var categoria = await _categoriaService.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = categoria.Id },
                categoria
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaRespuestaDto>>> ObtenerTodas()
    {
        var categorias = await _categoriaService.ObtenerTodasAsync();

        return Ok(categorias);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaRespuestaDto>> ObtenerPorId(int id)
    {
        try
        {
            var categoria = await _categoriaService.ObtenerPorIdAsync(id);

            if (categoria is null)
                return NotFound(new { mensaje = "Categoría no encontrada." });

            return Ok(categoria);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}
