// Generado desde SistemaVentasUnificado.sql (tabla `venta`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Ventas.Entidades;

/// <summary>Tabla <c>venta</c> (módulo Ventas).</summary>
[Table("venta")]
public class Venta
{
    [Key]
    [Column("id_venta", TypeName = "bigint")]
    public long IdVenta { get; set; }

    [Column("id_cliente", TypeName = "bigint")]
    public long IdCliente { get; set; }

    [Column("id_turno", TypeName = "bigint")]
    public long IdTurno { get; set; }

    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("fecha", TypeName = "datetime(6)")]
    public DateTime Fecha { get; set; } = DateTime.Now;

    /// <summary>Valores: BORRADOR, CONFIRMADA, ANULADA.</summary>
    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "BORRADOR";

    [ForeignKey(nameof(IdCliente))]
    public Cliente Cliente { get; set; } = null!;

    [ForeignKey(nameof(IdTurno))]
    public Turno Turno { get; set; } = null!;

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;

    [InverseProperty(nameof(DetalleVenta.Venta))]
    public List<DetalleVenta> Detalles { get; set; } = [];
}
