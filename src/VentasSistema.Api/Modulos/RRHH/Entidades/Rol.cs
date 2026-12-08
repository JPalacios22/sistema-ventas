// Generado desde SistemaVentasUnificado.sql (tabla `rol`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>rol</c> (módulo RRHH).</summary>
[Table("rol")]
public class Rol
{
    [Key]
    [Column("id_rol", TypeName = "bigint")]
    public long IdRol { get; set; }

    [Column("nombre", TypeName = "varchar(100)")]
    public string Nombre { get; set; } = null!;

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }

    [Column("estado", TypeName = "tinyint(1)")]
    public bool Estado { get; set; } = true;
}
