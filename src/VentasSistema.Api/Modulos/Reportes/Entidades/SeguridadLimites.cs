// Generado desde SistemaVentasUnificado.sql (tabla `seguridad_limites`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Reportes.Entidades;

/// <summary>Tabla <c>seguridad_limites</c> (módulo Reportes).</summary>
/// <remarks>Reglas de la base: rango_maximo_dias &gt; 0.</remarks>
[Table("seguridad_limites")]
public class SeguridadLimites
{
    [Key]
    [Column("id_seguridad_limites", TypeName = "bigint")]
    public long IdSeguridadLimites { get; set; }

    [Column("id_catalogo", TypeName = "bigint")]
    public long IdCatalogo { get; set; }

    [Column("id_rol", TypeName = "bigint")]
    public long IdRol { get; set; }

    [Column("rango_maximo_dias", TypeName = "int")]
    public int RangoMaximoDias { get; set; } = 30;

    [Column("permiso_exportar", TypeName = "tinyint(1)")]
    public bool PermisoExportar { get; set; }

    [Column("enmascarar_datos_sensibles", TypeName = "tinyint(1)")]
    public bool EnmascararDatosSensibles { get; set; } = true;

    [Column("estado", TypeName = "tinyint(1)")]
    public bool Estado { get; set; } = true;

    [ForeignKey(nameof(IdCatalogo))]
    public ReportesCatalogo Catalogo { get; set; } = null!;

    [ForeignKey(nameof(IdRol))]
    public Rol Rol { get; set; } = null!;
}
