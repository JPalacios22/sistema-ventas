// Generado desde SistemaVentasUnificado.sql (tabla `filtro_reporte`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Reportes.Entidades;

/// <summary>Tabla <c>filtro_reporte</c> (módulo Reportes).</summary>
/// <remarks>Reglas de la base: fecha_fin &gt;= fecha_inicio.</remarks>
[Table("filtro_reporte")]
public class FiltroReporte
{
    [Key]
    [Column("id_filtro_reporte", TypeName = "bigint")]
    public long IdFiltroReporte { get; set; }

    [Column("id_reporte", TypeName = "bigint")]
    public long IdReporte { get; set; }

    [Column("id_modulo", TypeName = "bigint")]
    public long IdModulo { get; set; }

    [Column("fecha_inicio", TypeName = "date")]
    public DateOnly FechaInicio { get; set; }

    [Column("fecha_fin", TypeName = "date")]
    public DateOnly FechaFin { get; set; }

    [Column("rango_comparacion", TypeName = "varchar(50)")]
    public string? RangoComparacion { get; set; }

    [Column("criterios_extra", TypeName = "json")]
    public string? CriteriosExtra { get; set; }

    [ForeignKey(nameof(IdReporte))]
    public Reporte Reporte { get; set; } = null!;

    [ForeignKey(nameof(IdModulo))]
    public ModuloSistema Modulo { get; set; } = null!;
}
