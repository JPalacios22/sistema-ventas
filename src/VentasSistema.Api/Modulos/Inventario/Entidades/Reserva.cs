// Generado desde SistemaVentasUnificado.sql (tabla `reserva`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>reserva</c> (módulo Inventario).</summary>
[Table("reserva")]
public class Reserva
{
    [Key]
    [Column("id_reserva", TypeName = "bigint")]
    public long IdReserva { get; set; }

    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("id_cliente", TypeName = "bigint")]
    public long IdCliente { get; set; }

    [Column("id_venta", TypeName = "bigint")]
    public long? IdVenta { get; set; }

    [Column("fecha_reserva", TypeName = "datetime(6)")]
    public DateTime FechaReserva { get; set; } = DateTime.Now;

    [Column("fecha_expiracion", TypeName = "datetime(6)")]
    public DateTime? FechaExpiracion { get; set; }

    /// <summary>Valores: ACTIVA, CONSUMIDA, CANCELADA, EXPIRADA.</summary>
    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "ACTIVA";

    [Column("observacion", TypeName = "varchar(255)")]
    public string? Observacion { get; set; }

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;

    [ForeignKey(nameof(IdCliente))]
    public Cliente Cliente { get; set; } = null!;

    [ForeignKey(nameof(IdVenta))]
    public Venta? Venta { get; set; }

    [InverseProperty(nameof(DetalleReserva.Reserva))]
    public List<DetalleReserva> Detalles { get; set; } = [];
}
