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
    public async Task<IActionResult> Crear([FromBody] CrearActivoDto dto)
    {
        try
        {
            var activo = await _service.CrearAsync(dto);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = activo.Id },
                activo);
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

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        try
        {
            var activo = await _service.ObtenerPorIdAsync(id);

            if (activo is null)
                return NotFound(new { mensaje = "Activo no encontrado." });

            return Ok(activo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ActualizarActivoDto dto)
    {
        try
        {
            var activo = await _service.ActualizarAsync(id, dto);

            if (activo is null)
                return NotFound(new { mensaje = "Activo no encontrado." });

            return Ok(activo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(
        int id,
        [FromBody] ActualizarEstadoActivoDto dto)
    {
        try
        {
            var activo = await _service.CambiarEstadoAsync(id, dto);

            if (activo is null)
                return NotFound(new { mensaje = "Activo no encontrado." });

            return Ok(activo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id:int}/historial")]
    public async Task<IActionResult> ObtenerHistorial(int id)
    {
        try
        {
            var historial = await _service.ObtenerHistorialAsync(id);
            return Ok(historial);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}
