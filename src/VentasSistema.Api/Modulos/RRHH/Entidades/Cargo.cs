// Generado desde SistemaVentasUnificado.sql (tabla `cargo`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>cargo</c> (módulo RRHH).</summary>
[Table("cargo")]
public class Cargo
{
    [Key]
    [Column("id_cargo", TypeName = "bigint")]
    public long IdCargo { get; set; }

    [Column("nombre", TypeName = "varchar(100)")]
    public string Nombre { get; set; } = null!;

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }
}
