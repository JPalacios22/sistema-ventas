// Generado desde SistemaVentasUnificado.sql (tabla `detalle_reserva`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>detalle_reserva</c> (módulo Inventario).</summary>
/// <remarks>Reglas de la base: cantidad &gt; 0.</remarks>
[Table("detalle_reserva")]
public class DetalleReserva
{
    [Key]
    [Column("id_detalle_reserva", TypeName = "bigint")]
    public long IdDetalleReserva { get; set; }

    [Column("id_reserva", TypeName = "bigint")]
    public long IdReserva { get; set; }

    [Column("id_producto", TypeName = "bigint")]
    public long IdProducto { get; set; }

    [Column("id_almacen", TypeName = "bigint")]
    public long IdAlmacen { get; set; }

    [Column("cantidad", TypeName = "int")]
    public int Cantidad { get; set; }

    [ForeignKey(nameof(IdReserva))]
    public Reserva Reserva { get; set; } = null!;

    [ForeignKey(nameof(IdProducto))]
    public Producto Producto { get; set; } = null!;

    [ForeignKey(nameof(IdAlmacen))]
    public Almacen Almacen { get; set; } = null!;
}
