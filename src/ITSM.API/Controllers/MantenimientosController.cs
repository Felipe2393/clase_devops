
using ITSM.Application.DTOs.Mantenimientos;
using ITSM.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ITSM.API.Controllers;

[ApiController]
[Route("api/mantenimientos")]
public class MantenimientosController : ControllerBase
{
    private readonly IMantenimientoService _service;

    public MantenimientosController(IMantenimientoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearMantenimientoDto dto)
    {
        try
        {
            var mantenimiento = await _service.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = mantenimiento.Id },
                mantenimiento
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var mantenimientos = await _service.ObtenerTodosAsync();

        return Ok(mantenimientos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var mantenimiento = await _service.ObtenerPorIdAsync(id);

        if (mantenimiento is null)
            return NotFound(new { mensaje = "Mantenimiento no encontrado." });

        return Ok(mantenimiento);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(
        int id,
        ActualizarMantenimientoDto dto)
    {
        try
        {
            var mantenimiento = await _service.ActualizarAsync(id, dto);

            if (mantenimiento is null)
                return NotFound(new { mensaje = "Mantenimiento no encontrado." });

            return Ok(mantenimiento);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}
