using ClientesApi.DTOs;
using ClientesApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    // GET: api/clientes 
    [HttpGet]
    public async Task<ActionResult<List<ClienteDto>>> ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodosAsync());
    }

    // GET: api/clientes/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ClienteDto>> ObtenerPorId(int id)
    {
        var cliente = await _service.ObtenerPorIdAsync(id);
        if (cliente == null) return NotFound();
        return Ok(cliente);
    }

    // POST: api/clientes
    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Crear(ClienteCrearDto dto)
    {
        var cliente = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = cliente.Id }, cliente);
    }

    // PUT: api/clientes/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, ClienteCrearDto dto)
    {
        var actualizado = await _service.ActualizarAsync(id, dto);
        if (!actualizado) return NotFound();
        return NoContent();
    }

    // DELETE: api/clientes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _service.EliminarAsync(id);
        if (!eliminado) return NotFound();
        return NoContent();
    }
}
