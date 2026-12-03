
using ITSM.Application.DTOs.Incidencias;
using ITSM.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ITSM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidenciasController : ControllerBase
{
    private readonly IIncidenciaService _incidenciaService;

    public IncidenciasController(IIncidenciaService incidenciaService)
    {
        _incidenciaService = incidenciaService;
    }

    [HttpPost]
    public async Task<ActionResult<IncidenciaRespuestaDto>> Crear(
        [FromBody] CrearIncidenciaDto dto)
    {
        try
        {
            var incidencia = await _incidenciaService.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = incidencia.Id },
                incidencia
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<IncidenciaRespuestaDto>>> ObtenerTodas()
    {
        var incidencias = await _incidenciaService.ObtenerTodasAsync();

        return Ok(incidencias);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<IncidenciaRespuestaDto>> ObtenerPorId(int id)
    {
        try
        {
            var incidencia = await _incidenciaService.ObtenerPorIdAsync(id);

            if (incidencia is null)
                return NotFound(new { mensaje = "Incidencia no encontrada." });

            return Ok(incidencia);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:int}/asignar")]
    public async Task<ActionResult<IncidenciaRespuestaDto>> AsignarTecnico(
        int id,
        [FromBody] AsignarTecnicoDto dto)
    {
        try
        {
            var incidencia = await _incidenciaService.AsignarTecnicoAsync(id, dto);

            if (incidencia is null)
                return NotFound(new { mensaje = "Incidencia no encontrada." });

            return Ok(incidencia);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:int}/estado")]
    public async Task<ActionResult<IncidenciaRespuestaDto>> CambiarEstado(
        int id,
        [FromBody] ActualizarEstadoIncidenciaDto dto)
    {
        try
        {
            var incidencia = await _incidenciaService.CambiarEstadoAsync(id, dto);

            if (incidencia is null)
                return NotFound(new { mensaje = "Incidencia no encontrada." });

            return Ok(incidencia);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id:int}/historial")]
public async Task<ActionResult<IEnumerable<HistorialIncidenciaRespuestaDto>>> ObtenerHistorial(int id)
{
    try
    {
        var historial = await _incidenciaService.ObtenerHistorialAsync(id);

        return Ok(historial);
    }
    catch (ArgumentException ex)
    {
        if (ex.Message == "La incidencia no existe.")
            return NotFound(new { mensaje = ex.Message });

        return BadRequest(new { mensaje = ex.Message });
    }
}
}
