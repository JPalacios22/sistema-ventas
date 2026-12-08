// Generado desde SistemaVentasUnificado.sql (tabla `permiso_sistema`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>permiso_sistema</c> (módulo RRHH).</summary>
[Table("permiso_sistema")]
public class PermisoSistema
{
    [Key]
    [Column("id_permiso_sistema", TypeName = "bigint")]
    public long IdPermisoSistema { get; set; }

    [Column("id_modulo", TypeName = "bigint")]
    public long IdModulo { get; set; }

    [Column("accion", TypeName = "varchar(100)")]
    public string Accion { get; set; } = null!;

    [ForeignKey(nameof(IdModulo))]
    public ModuloSistema Modulo { get; set; } = null!;
}
