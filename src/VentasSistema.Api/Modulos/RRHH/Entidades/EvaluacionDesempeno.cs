// Generado desde SistemaVentasUnificado.sql (tabla `evaluacion_desempeno`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>evaluacion_desempeno</c> (módulo RRHH).</summary>
/// <remarks>Reglas de la base: calificacion between 0 and 100.</remarks>
[Table("evaluacion_desempeno")]
public class EvaluacionDesempeno
{
    [Key]
    [Column("id_evaluacion_desempeno", TypeName = "bigint")]
    public long IdEvaluacionDesempeno { get; set; }

    [Column("id_empleado", TypeName = "bigint")]
    public long IdEmpleado { get; set; }

    [Column("id_evaluador", TypeName = "bigint")]
    public long? IdEvaluador { get; set; }

    [Column("fecha", TypeName = "date")]
    public DateOnly Fecha { get; set; }

    [Column("calificacion", TypeName = "decimal(5,2)")]
    public decimal Calificacion { get; set; }

    [Column("observaciones", TypeName = "text")]
    public string? Observaciones { get; set; }

    [ForeignKey(nameof(IdEmpleado))]
    public Empleado Empleado { get; set; } = null!;

    [ForeignKey(nameof(IdEvaluador))]
    public Empleado? Evaluador { get; set; }
}
