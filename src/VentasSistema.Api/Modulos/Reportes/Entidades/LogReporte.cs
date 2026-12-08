// Generado desde SistemaVentasUnificado.sql (tabla `log_reporte`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Reportes.Entidades;

/// <summary>Tabla <c>log_reporte</c> (módulo Reportes).</summary>
[Table("log_reporte")]
public class LogReporte
{
    [Key]
    [Column("id_log_reporte", TypeName = "bigint")]
    public long IdLogReporte { get; set; }

    [Column("id_empleado", TypeName = "bigint")]
    public long IdEmpleado { get; set; }

    [Column("tipo_reporte", TypeName = "varchar(50)")]
    public string TipoReporte { get; set; } = null!;

    [Column("parametros_filtro", TypeName = "json")]
    public string? ParametrosFiltro { get; set; }

    [Column("fecha_generacion", TypeName = "datetime(6)")]
    public DateTime FechaGeneracion { get; set; } = DateTime.Now;

    [ForeignKey(nameof(IdEmpleado))]
    public Empleado Empleado { get; set; } = null!;
}
