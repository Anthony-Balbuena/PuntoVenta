using System.ComponentModel.DataAnnotations;

namespace PuntoVenta.Application.Ventas;

public sealed class VentaLineaFormModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto válido.")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public int Cantidad { get; set; }
}
