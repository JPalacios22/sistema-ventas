// Generado desde SistemaVentasUnificado.sql (tabla `ejecucion_automatica`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Reportes.Entidades;

/// <summary>Tabla <c>ejecucion_automatica</c> (módulo Reportes).</summary>
[Table("ejecucion_automatica")]
public class EjecucionAutomatica
{
    [Key]
    [Column("id_ejecucion_automatica", TypeName = "bigint")]
    public long IdEjecucionAutomatica { get; set; }

    [Column("id_catalogo", TypeName = "bigint")]
    public long IdCatalogo { get; set; }

    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("hora_programada", TypeName = "time")]
    public TimeOnly HoraProgramada { get; set; }

    /// <summary>Valores: DIARIA, SEMANAL, MENSUAL.</summary>
    [Column("frecuencia", TypeName = "varchar(10)")]
    public string Frecuencia { get; set; } = "DIARIA";

    [Column("estado_proceso", TypeName = "varchar(15)")]
    public string EstadoProceso { get; set; } = "ACTIVO";

    [Column("ultima_ejecucion", TypeName = "datetime(6)")]
    public DateTime? UltimaEjecucion { get; set; }

    [ForeignKey(nameof(IdCatalogo))]
    public ReportesCatalogo Catalogo { get; set; } = null!;

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;
}
