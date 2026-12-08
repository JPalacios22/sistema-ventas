// Generado desde SistemaVentasUnificado.sql (tabla `permiso_laboral`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>permiso_laboral</c> (módulo RRHH).</summary>
/// <remarks>Reglas de la base: fecha_fin &gt;= fecha_inicio.</remarks>
[Table("permiso_laboral")]
public class PermisoLaboral
{
    [Key]
    [Column("id_permiso_laboral", TypeName = "bigint")]
    public long IdPermisoLaboral { get; set; }

    [Column("id_empleado", TypeName = "bigint")]
    public long IdEmpleado { get; set; }

    [Column("fecha_inicio", TypeName = "date")]
    public DateOnly FechaInicio { get; set; }

    [Column("fecha_fin", TypeName = "date")]
    public DateOnly FechaFin { get; set; }

    [Column("estado", TypeName = "varchar(30)")]
    public string Estado { get; set; } = "PENDIENTE";

    [Column("motivo", TypeName = "varchar(255)")]
    public string Motivo { get; set; } = null!;

    [ForeignKey(nameof(IdEmpleado))]
    public Empleado Empleado { get; set; } = null!;
}
