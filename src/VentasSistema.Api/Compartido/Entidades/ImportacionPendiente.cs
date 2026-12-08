// Generado desde SistemaVentasUnificado.sql (tabla `importacion_pendiente`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Compartido.Entidades;

/// <summary>Tabla <c>importacion_pendiente</c> (módulo Compartido).</summary>
[Table("importacion_pendiente")]
public class ImportacionPendiente
{
    [Key]
    [Column("id_importacion_pendiente", TypeName = "bigint")]
    public long IdImportacionPendiente { get; set; }

    [Column("archivo", TypeName = "varchar(100)")]
    public string Archivo { get; set; } = null!;

    [Column("tabla_origen", TypeName = "varchar(100)")]
    public string TablaOrigen { get; set; } = null!;

    [Column("clave_origen", TypeName = "varchar(100)")]
    public string ClaveOrigen { get; set; } = null!;

    [Column("registro_original", TypeName = "json")]
    public string RegistroOriginal { get; set; } = null!;

    [Column("motivo", TypeName = "text")]
    public string Motivo { get; set; } = null!;

    [Column("resuelto", TypeName = "tinyint(1)")]
    public bool Resuelto { get; set; }
}
