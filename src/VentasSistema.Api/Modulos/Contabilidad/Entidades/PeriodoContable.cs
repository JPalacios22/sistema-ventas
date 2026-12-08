// Generado desde SistemaVentasUnificado.sql (tabla `periodo_contable`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>periodo_contable</c> (módulo Contabilidad).</summary>
/// <remarks>Reglas de la base: fecha_fin &gt;= fecha_inicio.</remarks>
[Table("periodo_contable")]
public class PeriodoContable
{
    [Key]
    [Column("id_periodo_contable", TypeName = "bigint")]
    public long IdPeriodoContable { get; set; }

    [Column("fecha_inicio", TypeName = "date")]
    public DateOnly FechaInicio { get; set; }

    [Column("fecha_fin", TypeName = "date")]
    public DateOnly FechaFin { get; set; }

    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "ABIERTO";

    [Column("fecha_validacion", TypeName = "datetime(6)")]
    public DateTime? FechaValidacion { get; set; }

    [Column("id_usuario_validador", TypeName = "bigint")]
    public long? IdUsuarioValidador { get; set; }

    [ForeignKey(nameof(IdUsuarioValidador))]
    public Usuario? UsuarioValidador { get; set; }
}
