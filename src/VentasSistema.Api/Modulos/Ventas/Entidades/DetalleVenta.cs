// Generado desde SistemaVentasUnificado.sql (tabla `detalle_venta`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Ventas.Entidades;

/// <summary>Tabla <c>detalle_venta</c> (módulo Ventas).</summary>
/// <remarks>Reglas de la base: costo_unitario &gt;= 0.</remarks>
[Table("detalle_venta")]
public class DetalleVenta
{
    [Key]
    [Column("id_detalle_venta", TypeName = "bigint")]
    public long IdDetalleVenta { get; set; }

    [Column("id_venta", TypeName = "bigint")]
    public long IdVenta { get; set; }

    [Column("id_producto", TypeName = "bigint")]
    public long IdProducto { get; set; }

    [Column("id_almacen", TypeName = "bigint")]
    public long? IdAlmacen { get; set; }

    [Column("cantidad", TypeName = "int")]
    public int Cantidad { get; set; }

    [Column("precio_unitario", TypeName = "decimal(15,2)")]
    public decimal PrecioUnitario { get; set; }

    [Column("descripcion_aplicada", TypeName = "varchar(250)")]
    public string DescripcionAplicada { get; set; } = "";

    [Column("porcentaje_descuento", TypeName = "decimal(5,2)")]
    public decimal PorcentajeDescuento { get; set; }

    [Column("tasa_iva", TypeName = "decimal(5,2)")]
    public decimal TasaIva { get; set; }

    [Column("costo_unitario", TypeName = "decimal(15,2)")]
    public decimal CostoUnitario { get; set; }

    [ForeignKey(nameof(IdVenta))]
    public Venta Venta { get; set; } = null!;

    [ForeignKey(nameof(IdProducto))]
    public Producto Producto { get; set; } = null!;

    [ForeignKey(nameof(IdAlmacen))]
    public Almacen? Almacen { get; set; }
}
