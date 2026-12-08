// Generado desde SistemaVentasUnificado.sql (tabla `periodo_nomina`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>periodo_nomina</c> (módulo RRHH).</summary>
/// <remarks>Reglas de la base: fecha_fin &gt;= fecha_inicio.</remarks>
[Table("periodo_nomina")]
public class PeriodoNomina
{
    [Key]
    [Column("id_periodo_nomina", TypeName = "bigint")]
    public long IdPeriodoNomina { get; set; }

    [Column("fecha_inicio", TypeName = "date")]
    public DateOnly FechaInicio { get; set; }

    [Column("fecha_fin", TypeName = "date")]
    public DateOnly FechaFin { get; set; }

    [Column("estado", TypeName = "varchar(30)")]
    public string Estado { get; set; } = "ABIERTO";
}
