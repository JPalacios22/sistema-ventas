// Generado desde SistemaVentasUnificado.sql (tabla `sistema_cache`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Reportes.Entidades;

/// <summary>Tabla <c>sistema_cache</c> (módulo Reportes).</summary>
/// <remarks>Reglas de la base: tiempo_expiracion &gt; 0.</remarks>
[Table("sistema_cache")]
public class SistemaCache
{
    [Key]
    [Column("id_sistema_cache", TypeName = "bigint")]
    public long IdSistemaCache { get; set; }

    [Column("id_catalogo", TypeName = "bigint")]
    public long IdCatalogo { get; set; }

    [Column("hash_consulta", TypeName = "varchar(64)")]
    public string HashConsulta { get; set; } = null!;

    [Column("datos_json", TypeName = "json")]
    public string DatosJson { get; set; } = null!;

    [Column("tiempo_expiracion", TypeName = "int")]
    public int TiempoExpiracion { get; set; } = 600;

    [Column("frecuencia_consulta", TypeName = "int")]
    public int FrecuenciaConsulta { get; set; } = 1;

    [Column("fecha_creacion", TypeName = "datetime(6)")]
    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    [Column("fecha_expiracion", TypeName = "datetime(6)")]
    public DateTime FechaExpiracion { get; set; }

    [ForeignKey(nameof(IdCatalogo))]
    public ReportesCatalogo Catalogo { get; set; } = null!;
}
