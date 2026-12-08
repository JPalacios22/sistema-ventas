// Generado desde SistemaVentasUnificado.sql (tabla `detalle_reposicion`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>detalle_reposicion</c> (módulo Inventario).</summary>
/// <remarks>Reglas de la base: costo_unitario &gt;= 0.</remarks>
[Table("detalle_reposicion")]
public class DetalleReposicion
{
    [Key]
    [Column("id_detalle_reposicion", TypeName = "bigint")]
    public long IdDetalleReposicion { get; set; }

    [Column("id_reposicion", TypeName = "bigint")]
    public long IdReposicion { get; set; }

    [Column("id_producto", TypeName = "bigint")]
    public long IdProducto { get; set; }

    [Column("id_almacen", TypeName = "bigint")]
    public long IdAlmacen { get; set; }

    [Column("cantidad", TypeName = "int")]
    public int Cantidad { get; set; }

    [Column("costo_unitario", TypeName = "decimal(15,2)")]
    public decimal CostoUnitario { get; set; }

    [ForeignKey(nameof(IdReposicion))]
    public Reposicion Reposicion { get; set; } = null!;

    [ForeignKey(nameof(IdProducto))]
    public Producto Producto { get; set; } = null!;

    [ForeignKey(nameof(IdAlmacen))]
    public Almacen Almacen { get; set; } = null!;
}
