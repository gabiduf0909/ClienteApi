using ClientesApi.DTOs;
using ClientesApi.Models;
using ClientesApi.Repositories;

namespace ClientesApi.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ClienteDto>> ObtenerTodosAsync()
    {
        var clientes = await _repository.ObtenerTodosAsync();
        return clientes.Select(MapearADto).ToList();
    }

    public async Task<ClienteDto?> ObtenerPorIdAsync(int id)
    {
        var cliente = await _repository.ObtenerPorIdAsync(id);
        return cliente == null ? null : MapearADto(cliente);
    }

    public async Task<ClienteDto> CrearAsync(ClienteCrearDto dto)
    {
        var cliente = new Cliente
        {
            Nombre = dto.Nombre,
            Documento = dto.Documento,
            Email = dto.Email,
            Telefono = dto.Telefono
        };

        var creado = await _repository.CrearAsync(cliente);
        return MapearADto(creado);
    }

    public async Task<bool> ActualizarAsync(int id, ClienteCrearDto dto)
    {
        var cliente = await _repository.ObtenerPorIdAsync(id);
        if (cliente == null) return false;

        cliente.Nombre = dto.Nombre;
        cliente.Documento = dto.Documento;
        cliente.Email = dto.Email;
        cliente.Telefono = dto.Telefono;

        await _repository.ActualizarAsync(cliente);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var cliente = await _repository.ObtenerPorIdAsync(id);
        if (cliente == null) return false;

        await _repository.EliminarAsync(cliente);
        return true;
    }

    private static ClienteDto MapearADto(Cliente c) => new()
    {
        Id = c.Id,
        Nombre = c.Nombre,
        Documento = c.Documento,
        Email = c.Email,
        Telefono = c.Telefono
    };
}
