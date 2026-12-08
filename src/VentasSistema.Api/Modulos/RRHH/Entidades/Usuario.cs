// Generado desde SistemaVentasUnificado.sql (tabla `usuario`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>usuario</c> (módulo RRHH).</summary>
[Table("usuario")]
public class Usuario
{
    [Key]
    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("id_persona", TypeName = "bigint")]
    public long IdPersona { get; set; }

    [Column("id_rol", TypeName = "bigint")]
    public long IdRol { get; set; }

    [Column("nombre_usuario", TypeName = "varchar(50)")]
    public string NombreUsuario { get; set; } = null!;

    [Column("contrasena_hash", TypeName = "varchar(255)")]
    public string ContrasenaHash { get; set; } = null!;

    [Column("fecha_creacion", TypeName = "datetime(6)")]
    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "ACTIVO";

    [ForeignKey(nameof(IdPersona))]
    public Persona Persona { get; set; } = null!;

    [ForeignKey(nameof(IdRol))]
    public Rol Rol { get; set; } = null!;
}
