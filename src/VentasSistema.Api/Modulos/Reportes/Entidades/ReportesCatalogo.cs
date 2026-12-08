// Generado desde SistemaVentasUnificado.sql (tabla `reportes_catalogo`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Reportes.Entidades;

/// <summary>Tabla <c>reportes_catalogo</c> (módulo Reportes).</summary>
[Table("reportes_catalogo")]
public class ReportesCatalogo
{
    [Key]
    [Column("id_reportes_catalogo", TypeName = "bigint")]
    public long IdReportesCatalogo { get; set; }

    [Column("id_modulo", TypeName = "bigint")]
    public long IdModulo { get; set; }

    [Column("codigo_reporte", TypeName = "varchar(25)")]
    public string CodigoReporte { get; set; } = null!;

    [Column("nombre_reporte", TypeName = "varchar(100)")]
    public string NombreReporte { get; set; } = null!;

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }

    [Column("activo", TypeName = "tinyint(1)")]
    public bool Activo { get; set; } = true;

    [Column("fecha_creacion", TypeName = "datetime(6)")]
    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    [ForeignKey(nameof(IdModulo))]
    public ModuloSistema Modulo { get; set; } = null!;
}
