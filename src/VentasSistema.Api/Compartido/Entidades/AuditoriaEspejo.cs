// Generado desde SistemaVentasUnificado.sql (tabla `auditoria_espejo`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Compartido.Entidades;

/// <summary>Tabla <c>auditoria_espejo</c> (módulo Compartido).</summary>
[Table("auditoria_espejo")]
public class AuditoriaEspejo
{
    [Key]
    [Column("id_auditoria", TypeName = "bigint")]
    public long IdAuditoria { get; set; }

    [Column("tabla_afectada", TypeName = "varchar(64)")]
    public string TablaAfectada { get; set; } = null!;

    [Column("clave_registro", TypeName = "json")]
    public string ClaveRegistro { get; set; } = null!;

    /// <summary>Valores: INSERT, UPDATE, DELETE.</summary>
    [Column("operacion", TypeName = "varchar(6)")]
    public string Operacion { get; set; } = null!;

    [Column("valor_anterior", TypeName = "json")]
    public string? ValorAnterior { get; set; }

    [Column("valor_nuevo", TypeName = "json")]
    public string? ValorNuevo { get; set; }

    [Column("usuario_mysql", TypeName = "varchar(288)")]
    public string UsuarioMysql { get; set; } = null!;

    [Column("usuario_aplicacion", TypeName = "varchar(150)")]
    public string? UsuarioAplicacion { get; set; }

    [Column("id_usuario_aplicacion", TypeName = "bigint")]
    public long? IdUsuarioAplicacion { get; set; }

    [Column("ip_origen", TypeName = "varchar(45)")]
    public string? IpOrigen { get; set; }

    [Column("motivo", TypeName = "text")]
    public string? Motivo { get; set; }

    [Column("fecha_hora", TypeName = "datetime(6)")]
    public DateTime FechaHora { get; set; } = DateTime.Now;
}
