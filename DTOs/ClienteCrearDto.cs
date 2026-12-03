using System.ComponentModel.DataAnnotations;

namespace ClientesApi.DTOs;

public class ClienteCrearDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El documento es obligatorio")]
    [MaxLength(20)]
    public string Documento { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email inválido")]
    public string? Email { get; set; }

    public string? Telefono { get; set; }
}
