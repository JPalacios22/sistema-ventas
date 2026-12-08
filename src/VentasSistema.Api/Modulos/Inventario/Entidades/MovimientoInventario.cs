// Generado desde SistemaVentasUnificado.sql (tabla `movimiento_inventario`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>movimiento_inventario</c> (módulo Inventario).</summary>
/// <remarks>Reglas de la base: ((((id_reserva is not null) + (id_devolucion is not null)) + (id_reposicion is not null)) + (id_detalle_venta is not null)) &lt;= 1.</remarks>
[Table("movimiento_inventario")]
public class MovimientoInventario
{
    [Key]
    [Column("id_movimiento_inventario", TypeName = "bigint")]
    public long IdMovimientoInventario { get; set; }

    [Column("id_kardex", TypeName = "bigint")]
    public long IdKardex { get; set; }

    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("id_reserva", TypeName = "bigint")]
    public long? IdReserva { get; set; }

    [Column("id_devolucion", TypeName = "bigint")]
    public long? IdDevolucion { get; set; }

    [Column("id_reposicion", TypeName = "bigint")]
    public long? IdReposicion { get; set; }

    [Column("id_detalle_venta", TypeName = "bigint")]
    public long? IdDetalleVenta { get; set; }

    [Column("tipo_movimiento", TypeName = "varchar(10)")]
    public string TipoMovimiento { get; set; } = null!;

    [Column("motivo_movimiento", TypeName = "varchar(30)")]
    public string MotivoMovimiento { get; set; } = null!;

    [Column("cantidad", TypeName = "int")]
    public int Cantidad { get; set; }

    [Column("costo_unitario", TypeName = "decimal(15,2)")]
    public decimal CostoUnitario { get; set; }

    [Column("observacion", TypeName = "varchar(255)")]
    public string? Observacion { get; set; }

    [Column("fecha_movimiento", TypeName = "datetime(6)")]
    public DateTime FechaMovimiento { get; set; } = DateTime.Now;

    [ForeignKey(nameof(IdKardex))]
    public Kardex Kardex { get; set; } = null!;

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;

    [ForeignKey(nameof(IdReserva))]
    public Reserva? Reserva { get; set; }

    [ForeignKey(nameof(IdDevolucion))]
    public Devolucion? Devolucion { get; set; }

    [ForeignKey(nameof(IdReposicion))]
    public Reposicion? Reposicion { get; set; }

    [ForeignKey(nameof(IdDetalleVenta))]
    public DetalleVenta? DetalleVenta { get; set; }
}
