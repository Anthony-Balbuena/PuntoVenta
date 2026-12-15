using System.ComponentModel.DataAnnotations;

namespace PuntoVenta.Application.Catalogos;

public sealed class ProductoFormModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "El precio debe ser cero o mayor y no superar el máximo permitido.")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    public int Stock { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría válida.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    public string? CategoriaNombre { get; set; }

    public byte[] RowVersion { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Precio != decimal.Round(Precio, 2, MidpointRounding.ToEven))
        {
            yield return new ValidationResult(
                "El precio admite un máximo de dos decimales.",
                new[] { nameof(Precio) });
        }
    }
}
