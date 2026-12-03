using ClientesApi.DTOs;

namespace ClientesApi.Services;

public interface IClienteService
{
    Task<List<ClienteDto>> ObtenerTodosAsync();
    Task<ClienteDto?> ObtenerPorIdAsync(int id);
    Task<ClienteDto> CrearAsync(ClienteCrearDto dto);
    Task<bool> ActualizarAsync(int id, ClienteCrearDto dto);
    Task<bool> EliminarAsync(int id);
}
