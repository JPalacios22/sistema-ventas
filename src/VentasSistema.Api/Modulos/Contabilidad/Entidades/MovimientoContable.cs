// Generado desde SistemaVentasUnificado.sql (tabla `movimiento_contable`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>movimiento_contable</c> (módulo Contabilidad).</summary>
/// <remarks>Reglas de la base: monto &gt;= 0.</remarks>
[Table("movimiento_contable")]
public class MovimientoContable
{
    [Key]
    [Column("id_movimiento_contable", TypeName = "bigint")]
    public long IdMovimientoContable { get; set; }

    [Column("id_operacion", TypeName = "bigint")]
    public long IdOperacion { get; set; }

    [Column("fecha", TypeName = "date")]
    public DateOnly Fecha { get; set; }

    [Column("tipo", TypeName = "varchar(30)")]
    public string Tipo { get; set; } = null!;

    [Column("concepto", TypeName = "text")]
    public string? Concepto { get; set; }

    [Column("monto", TypeName = "decimal(15,2)")]
    public decimal Monto { get; set; }

    [Column("id_movimiento_dinero", TypeName = "bigint")]
    public long? IdMovimientoDinero { get; set; }

    [Column("estado", TypeName = "tinyint(1)")]
    public bool Estado { get; set; } = true;

    [ForeignKey(nameof(IdOperacion))]
    public OperacionContable Operacion { get; set; } = null!;

    [ForeignKey(nameof(IdMovimientoDinero))]
    public MovimientoDinero? MovimientoDinero { get; set; }
}
