// Generado desde SistemaVentasUnificado.sql (tabla `movimiento_dinero`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Tesoreria.Entidades;

/// <summary>Tabla <c>movimiento_dinero</c> (módulo Tesoreria).</summary>
/// <remarks>Reglas de la base: id_pago is null) or (tipo_operacion = 'COBRO'.</remarks>
[Table("movimiento_dinero")]
public class MovimientoDinero
{
    [Key]
    [Column("id_movimiento_dinero", TypeName = "bigint")]
    public long IdMovimientoDinero { get; set; }

    [Column("id_caja", TypeName = "bigint")]
    public long? IdCaja { get; set; }

    [Column("id_cuenta_bancaria", TypeName = "bigint")]
    public long? IdCuentaBancaria { get; set; }

    [Column("id_pago", TypeName = "bigint")]
    public long? IdPago { get; set; }

    [Column("id_devolucion", TypeName = "bigint")]
    public long? IdDevolucion { get; set; }

    [Column("id_garantia", TypeName = "bigint")]
    public long? IdGarantia { get; set; }

    [Column("id_asiento", TypeName = "bigint")]
    public long? IdAsiento { get; set; }

    [Column("tipo_operacion", TypeName = "varchar(10)")]
    public string TipoOperacion { get; set; } = null!;

    [Column("monto", TypeName = "decimal(15,2)")]
    public decimal Monto { get; set; }

    [Column("fecha_hora", TypeName = "datetime(6)")]
    public DateTime FechaHora { get; set; } = DateTime.Now;

    [ForeignKey(nameof(IdCaja))]
    public Caja? Caja { get; set; }

    [ForeignKey(nameof(IdCuentaBancaria))]
    public CuentaBancaria? CuentaBancaria { get; set; }

    [ForeignKey(nameof(IdPago))]
    public Pago? Pago { get; set; }

    [ForeignKey(nameof(IdDevolucion))]
    public Devolucion? Devolucion { get; set; }

    [ForeignKey(nameof(IdGarantia))]
    public Garantia? Garantia { get; set; }

    [ForeignKey(nameof(IdAsiento))]
    public AsientoContable? Asiento { get; set; }
}
