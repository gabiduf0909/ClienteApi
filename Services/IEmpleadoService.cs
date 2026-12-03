using ClientesApi.DTOs;

namespace ClientesApi.Services;

public interface IEmpleadoService
{
    Task<List<EmpleadoDto>> ObtenerTodosAsync();
    Task<EmpleadoDto?> ObtenerPorIdAsync(int id);
    Task<EmpleadoDto> CrearAsync(EmpleadoCrearDto dto);
    Task<bool> ActualizarAsync(int id, EmpleadoCrearDto  dto);
    Task<bool> EliminarAsync(int id);
}
