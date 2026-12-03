using ITSM.Application.DTOs.Activos;
using ITSM.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ITSM.API.Controllers;

[ApiController]
[Route("api/activos")]
public class ActivosController : ControllerBase
{
    private readonly IActivoService _service;

    public ActivosController(IActivoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearActivoDto dto)
    {
        try
        {
            var activo = await _service.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = activo.Id },
                activo
            );
        }
        catch (ArgumentException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var activos = await _service.ObtenerTodosAsync();

        return Ok(activos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var activo = await _service.ObtenerPorIdAsync(id);

        if (activo is null)
            return NotFound(new { mensaje = "Activo no encontrado." });

        return Ok(activo);
    }
}