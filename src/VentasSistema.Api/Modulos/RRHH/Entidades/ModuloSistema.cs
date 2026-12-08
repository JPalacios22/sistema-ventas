// Generado desde SistemaVentasUnificado.sql (tabla `modulo_sistema`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>modulo_sistema</c> (módulo RRHH).</summary>
[Table("modulo_sistema")]
public class ModuloSistema
{
    [Key]
    [Column("id_modulo_sistema", TypeName = "bigint")]
    public long IdModuloSistema { get; set; }

    [Column("nombre", TypeName = "varchar(100)")]
    public string Nombre { get; set; } = null!;
}
