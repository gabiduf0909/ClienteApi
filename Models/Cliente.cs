using System.ComponentModel.DataAnnotations.Schema;

namespace ClientesApi.Models;

[Table("clientes")]
public class Cliente
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("documento")]
    public string Documento { get; set; } = string.Empty;

    [Column("email")]
    public string? Email { get; set; }

    [Column("telefono")]
    public string? Telefono { get; set; }

    [Column("fecha_creacion", TypeName = "timestamp without time zone")]
    public DateTime? FechaCreacion { get; set; } =
        DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
}
