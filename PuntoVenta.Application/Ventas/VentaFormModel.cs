using System.ComponentModel.DataAnnotations;

namespace PuntoVenta.Application.Ventas;

public sealed class VentaFormModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente válido.")]
    public int ClienteId { get; set; }

    [MinLength(1, ErrorMessage = "Agregue al menos un producto a la venta.")]
    public List<VentaLineaFormModel> Detalles { get; set; } = [];
}
