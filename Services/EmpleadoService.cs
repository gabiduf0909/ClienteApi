using ClientesApi.DTOs;
using ClientesApi.Models;
using ClientesApi.Repositories;

namespace ClientesApi.Services;

public class EmpleadoService : IEmpleadoService
{
    private readonly IEmpleadoRepository _repository;

    public EmpleadoService(IEmpleadoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<EmpleadoDto>> ObtenerTodosAsync()
    {
        var empleados = await _repository.ObtenerTodosAsync();
        return empleados.Select(MapearADto).ToList();
    }

    public async Task<EmpleadoDto?> ObtenerPorIdAsync(int id)
    {
        var empleado = await _repository.ObtenerPorIdAsync(id);
        return empleado == null ? null : MapearADto(empleado);
    }

    public async Task<EmpleadoDto> CrearAsync(EmpleadoCrearDto dto)
    {
        var empleado = new Empleado
        {
            Nombre = dto.Nombre,
            Cargo = dto.Cargo,

        };

        var creado = await _repository.CrearAsync(empleado);
        return MapearADto(creado);
    }

    public async Task<bool> ActualizarAsync(int id, EmpleadoCrearDto dto)
    {
        var empleado = await _repository.ObtenerPorIdAsync(id);
        if (empleado == null) return false;

        empleado.Nombre = dto.Nombre;
        empleado.Cargo = dto.Cargo;

        await _repository.ActualizarAsync(empleado);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var empleado = await _repository.ObtenerPorIdAsync(id);
        if (empleado == null) return false;

        await _repository.EliminarAsync(empleado);
        return true;
    }

    private static EmpleadoDto MapearADto(Empleado e) => new()
    {
        Id = e.Id,
        Nombre = e.Nombre,
        Cargo = e.Cargo
    };
}
