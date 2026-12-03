using ClientesApi.Data;
using ClientesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientesApi.Repositories;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly AppDbContext _context;

    public EmpleadoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Empleado>> ObtenerTodosAsync()
    {
        return await _context.Empleados.OrderBy(e => e.Nombre).ToListAsync();
    }

    public async Task<Empleado?> ObtenerPorIdAsync(int id)
    {
        return await _context.Empleados.FindAsync(id);
    }

    public async Task<Empleado> CrearAsync(Empleado empleado)
    {
        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync();
        return empleado;
    }

    public async Task ActualizarAsync(Empleado empleado)
    {
        _context.Empleados.Update(empleado);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Empleado empleado)
    {
        _context.Empleados.Remove(empleado);
        await _context.SaveChangesAsync();
    }
}
