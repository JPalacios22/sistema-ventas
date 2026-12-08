// Generado desde SistemaVentasUnificado.sql (tabla `banco`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Tesoreria.Entidades;

/// <summary>Tabla <c>banco</c> (módulo Tesoreria).</summary>
[Table("banco")]
public class Banco
{
    [Key]
    [Column("id_banco", TypeName = "bigint")]
    public long IdBanco { get; set; }

    [Column("nombre", TypeName = "varchar(100)")]
    public string Nombre { get; set; } = null!;
}
