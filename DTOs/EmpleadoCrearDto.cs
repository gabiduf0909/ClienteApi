using System.ComponentModel.DataAnnotations;

namespace ClientesApi.DTOs;

public class EmpleadoCrearDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    public string? Cargo { get; set; } = string.Empty;

}
