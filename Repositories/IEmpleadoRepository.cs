using ClientesApi.Models;

namespace ClientesApi.Repositories;

public interface IEmpleadoRepository
{
    Task<List<Empleado>> ObtenerTodosAsync();
    Task<Empleado?> ObtenerPorIdAsync(int id);
    Task<Empleado> CrearAsync(Empleado empleado);
    Task ActualizarAsync(Empleado empleado);
    Task EliminarAsync(Empleado empleado);
}
