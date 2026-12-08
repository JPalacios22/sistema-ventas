// Generado desde SistemaVentasUnificado.sql (tabla `reporte`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Reportes.Entidades;

/// <summary>Tabla <c>reporte</c> (módulo Reportes).</summary>
[Table("reporte")]
public class Reporte
{
    [Key]
    [Column("id_reporte", TypeName = "bigint")]
    public long IdReporte { get; set; }

    [Column("id_catalogo", TypeName = "bigint")]
    public long IdCatalogo { get; set; }

    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("fecha_generacion", TypeName = "datetime(6)")]
    public DateTime FechaGeneracion { get; set; } = DateTime.Now;

    [Column("formato_salida", TypeName = "varchar(10)")]
    public string FormatoSalida { get; set; } = "PANTALLA";

    /// <summary>Valores: PENDIENTE, PROCESADO, ANULADO, ERROR.</summary>
    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "PROCESADO";

    [Column("ruta_documento", TypeName = "varchar(255)")]
    public string? RutaDocumento { get; set; }

    [ForeignKey(nameof(IdCatalogo))]
    public ReportesCatalogo Catalogo { get; set; } = null!;

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;

    [InverseProperty(nameof(DetalleReporte.Reporte))]
    public List<DetalleReporte> Detalles { get; set; } = [];
}
