// Generado desde SistemaVentasUnificado.sql (tabla `movimiento_nomina`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>movimiento_nomina</c> (módulo RRHH).</summary>
/// <remarks>Reglas de la base: monto &gt;= 0.</remarks>
[Table("movimiento_nomina")]
public class MovimientoNomina
{
    [Key]
    [Column("id_movimiento_nomina", TypeName = "bigint")]
    public long IdMovimientoNomina { get; set; }

    [Column("id_nomina", TypeName = "bigint")]
    public long IdNomina { get; set; }

    [Column("tipo", TypeName = "varchar(30)")]
    public string Tipo { get; set; } = null!;

    [Column("concepto", TypeName = "varchar(255)")]
    public string Concepto { get; set; } = null!;

    [Column("monto", TypeName = "decimal(15,2)")]
    public decimal Monto { get; set; }

    [ForeignKey(nameof(IdNomina))]
    public NominaEmpleado Nomina { get; set; } = null!;
}
