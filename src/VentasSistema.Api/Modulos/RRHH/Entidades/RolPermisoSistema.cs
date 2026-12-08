// Generado desde SistemaVentasUnificado.sql (tabla `rol_permiso_sistema`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>rol_permiso_sistema</c> (módulo RRHH).</summary>
[PrimaryKey(nameof(IdRol), nameof(IdPermisoSistema))]
[Table("rol_permiso_sistema")]
public class RolPermisoSistema
{
    [Column("id_rol", TypeName = "bigint")]
    public long IdRol { get; set; }

    [Column("id_permiso_sistema", TypeName = "bigint")]
    public long IdPermisoSistema { get; set; }

    [ForeignKey(nameof(IdRol))]
    public Rol Rol { get; set; } = null!;

    [ForeignKey(nameof(IdPermisoSistema))]
    public PermisoSistema PermisoSistema { get; set; } = null!;
}
