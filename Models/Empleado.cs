using System.ComponentModel.DataAnnotations.Schema;

namespace ClientesApi.Models;

[Table("empleado")]
public class Empleado
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("cargo")]
    public string? Cargo { get; set; } = string.Empty;

}
