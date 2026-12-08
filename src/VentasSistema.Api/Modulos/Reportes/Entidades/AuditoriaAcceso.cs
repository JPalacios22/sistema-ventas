// Generado desde SistemaVentasUnificado.sql (tabla `auditoria_acceso`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Reportes.Entidades;

/// <summary>Tabla <c>auditoria_acceso</c> (módulo Reportes).</summary>
[Table("auditoria_acceso")]
public class AuditoriaAcceso
{
    [Key]
    [Column("id_auditoria_acceso", TypeName = "bigint")]
    public long IdAuditoriaAcceso { get; set; }

    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("id_reporte", TypeName = "bigint")]
    public long? IdReporte { get; set; }

    [Column("fecha_hora", TypeName = "datetime(6)")]
    public DateTime FechaHora { get; set; } = DateTime.Now;

    [Column("modulo_consultado", TypeName = "varchar(30)")]
    public string ModuloConsultado { get; set; } = null!;

    /// <summary>Valores: CONSULTA, FILTRADO, EXPORTACION, ACCESO_DENEGADO.</summary>
    [Column("tipo_accion", TypeName = "varchar(20)")]
    public string TipoAccion { get; set; } = null!;

    [Column("ip_origen", TypeName = "varchar(45)")]
    public string? IpOrigen { get; set; }

    [Column("alerta_generada", TypeName = "varchar(150)")]
    public string? AlertaGenerada { get; set; }

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;

    [ForeignKey(nameof(IdReporte))]
    public Reporte? Reporte { get; set; }
}
