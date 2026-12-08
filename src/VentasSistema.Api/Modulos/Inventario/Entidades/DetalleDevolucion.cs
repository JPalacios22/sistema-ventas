// Generado desde SistemaVentasUnificado.sql (tabla `detalle_devolucion`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>detalle_devolucion</c> (módulo Inventario).</summary>
/// <remarks>Reglas de la base: cantidad &gt; 0.</remarks>
[Table("detalle_devolucion")]
public class DetalleDevolucion
{
    [Key]
    [Column("id_detalle_devolucion", TypeName = "bigint")]
    public long IdDetalleDevolucion { get; set; }

    [Column("id_devolucion", TypeName = "bigint")]
    public long IdDevolucion { get; set; }

    [Column("id_producto", TypeName = "bigint")]
    public long IdProducto { get; set; }

    [Column("id_almacen", TypeName = "bigint")]
    public long IdAlmacen { get; set; }

    [Column("cantidad", TypeName = "int")]
    public int Cantidad { get; set; }

    [Column("condicion_producto", TypeName = "varchar(30)")]
    public string? CondicionProducto { get; set; }

    [Column("reintegrar_stock", TypeName = "tinyint(1)")]
    public bool ReintegrarStock { get; set; }

    [ForeignKey(nameof(IdDevolucion))]
    public Devolucion Devolucion { get; set; } = null!;

    [ForeignKey(nameof(IdProducto))]
    public Producto Producto { get; set; } = null!;

    [ForeignKey(nameof(IdAlmacen))]
    public Almacen Almacen { get; set; } = null!;
}
