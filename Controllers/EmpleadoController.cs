using ClientesApi.DTOs;
using ClientesApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadoController : ControllerBase
{
    private readonly IEmpleadoService _service;

    public EmpleadoController(IEmpleadoService service)
    {
        _service = service;
    }

    // GET: api/empleado
    [HttpGet]
    public async Task<ActionResult<List<EmpleadoDto>>> ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodosAsync());
    }

    // GET: api/empleado/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EmpleadoDto>> ObtenerPorId(int id)
    {
        var empleado = await _service.ObtenerPorIdAsync(id);
        if (empleado     == null) return NotFound();
        return Ok(empleado);
    }

    // POST: api/empleado
    [HttpPost]
    public async Task<ActionResult<EmpleadoDto>> Crear(EmpleadoCrearDto dto)
    {
        var empleado = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = empleado.Id }, empleado);
    }

    // PUT: api/empleado/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, EmpleadoCrearDto dto)
    {
        var actualizado = await _service.ActualizarAsync(id, dto);
        if (!actualizado) return NotFound();
        return NoContent();
    }

    // DELETE: api/empleado/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _service.EliminarAsync(id);
        if (!eliminado) return NotFound();
        return NoContent();
    }
}
