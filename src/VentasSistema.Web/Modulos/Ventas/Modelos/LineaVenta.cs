using VentasSistema.Web.Modulos.Inventario.Modelos;

namespace VentasSistema.Web.Modulos.Ventas.Modelos;

/// <summary>Una línea de la venta en curso (todavía no guardada en la API).
/// Misma fórmula que la vista v_detalle_venta (CU-VEN-04): cada parte se redondea a 2 decimales como en MySQL.</summary>
public class LineaVenta(ProductoDto producto)
{
    public ProductoDto Producto { get; } = producto;

    public int Cantidad { get; set => field = Math.Max(1, value); } = 1;

    public decimal PorcentajeDescuento { get; set => field = Math.Clamp(value, 0, 100); }

    public decimal Bruto => R(Cantidad * Producto.PrecioUnitario);
    public decimal Descuento => R(Cantidad * Producto.PrecioUnitario * PorcentajeDescuento / 100);
    public decimal Subtotal => Bruto - Descuento;
    public decimal Iva => R(Subtotal * Producto.TasaIva / 100);
    public decimal Total => Subtotal + Iva;

    private static decimal R(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}
