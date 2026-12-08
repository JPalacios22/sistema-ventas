// Generado desde SistemaVentasUnificado.sql (tabla `departamento`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>departamento</c> (módulo RRHH).</summary>
[Table("departamento")]
public class Departamento
{
    [Key]
    [Column("id_departamento", TypeName = "bigint")]
    public long IdDepartamento { get; set; }

    [Column("nombre", TypeName = "varchar(100)")]
    public string Nombre { get; set; } = null!;

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }
}
