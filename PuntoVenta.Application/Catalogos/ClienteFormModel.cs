using System.ComponentModel.DataAnnotations;

namespace PuntoVenta.Application.Catalogos;

public sealed class ClienteFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "La cédula o RNC no puede superar los 20 caracteres.")]
    [Display(Name = "Cédula o RNC")]
    public string? CedulaORnc { get; set; }

    [StringLength(20, ErrorMessage = "El teléfono no puede superar los 20 caracteres.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(254, ErrorMessage = "El correo no puede superar los 254 caracteres.")]
    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
    [Display(Name = "Correo electrónico")]
    public string? Correo { get; set; }
}
