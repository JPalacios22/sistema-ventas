// Generado desde SistemaVentasUnificado.sql (tabla `configuracion_contable`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>configuracion_contable</c> (módulo Contabilidad).</summary>
[Table("configuracion_contable")]
public class ConfiguracionContable
{
    [Key]
    [Column("id_configuracion_contable", TypeName = "bigint")]
    public long IdConfiguracionContable { get; set; }

    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("moneda", TypeName = "varchar(10)")]
    public string Moneda { get; set; } = null!;

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }

    [Column("fecha_configuracion", TypeName = "datetime(6)")]
    public DateTime FechaConfiguracion { get; set; } = DateTime.Now;

    [Column("estado", TypeName = "tinyint(1)")]
    public bool Estado { get; set; } = true;

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;
}
