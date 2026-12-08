// Generado desde SistemaVentasUnificado.sql (tabla `nomina_empleado`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>nomina_empleado</c> (módulo RRHH).</summary>
/// <remarks>Reglas de la base: salario_base &gt;= 0.</remarks>
[Table("nomina_empleado")]
public class NominaEmpleado
{
    [Key]
    [Column("id_nomina_empleado", TypeName = "bigint")]
    public long IdNominaEmpleado { get; set; }

    [Column("id_empleado", TypeName = "bigint")]
    public long IdEmpleado { get; set; }

    [Column("id_periodo", TypeName = "bigint")]
    public long IdPeriodo { get; set; }

    [Column("salario_base", TypeName = "decimal(15,2)")]
    public decimal SalarioBase { get; set; }

    [Column("estado", TypeName = "varchar(30)")]
    public string Estado { get; set; } = "PENDIENTE";

    [ForeignKey(nameof(IdEmpleado))]
    public Empleado Empleado { get; set; } = null!;

    [ForeignKey(nameof(IdPeriodo))]
    public PeriodoNomina Periodo { get; set; } = null!;

    [InverseProperty(nameof(MovimientoNomina.Nomina))]
    public List<MovimientoNomina> Movimientos { get; set; } = [];
}
