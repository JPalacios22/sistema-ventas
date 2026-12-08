// Generado desde SistemaVentasUnificado.sql (tabla `vacacion`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>vacacion</c> (módulo RRHH).</summary>
/// <remarks>Reglas de la base: dias_solicitados &gt; 0.</remarks>
[Table("vacacion")]
public class Vacacion
{
    [Key]
    [Column("id_vacacion", TypeName = "bigint")]
    public long IdVacacion { get; set; }

    [Column("id_empleado", TypeName = "bigint")]
    public long IdEmpleado { get; set; }

    [Column("fecha_inicio", TypeName = "date")]
    public DateOnly FechaInicio { get; set; }

    [Column("fecha_fin", TypeName = "date")]
    public DateOnly FechaFin { get; set; }

    [Column("estado", TypeName = "varchar(30)")]
    public string Estado { get; set; } = "PENDIENTE";

    [Column("dias_solicitados", TypeName = "int")]
    public int DiasSolicitados { get; set; }

    [ForeignKey(nameof(IdEmpleado))]
    public Empleado Empleado { get; set; } = null!;
}
