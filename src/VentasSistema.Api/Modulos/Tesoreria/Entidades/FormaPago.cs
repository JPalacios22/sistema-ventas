// Generado desde SistemaVentasUnificado.sql (tabla `forma_pago`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Tesoreria.Entidades;

/// <summary>Tabla <c>forma_pago</c> (módulo Tesoreria).</summary>
[Table("forma_pago")]
public class FormaPago
{
    [Key]
    [Column("id_forma_pago", TypeName = "bigint")]
    public long IdFormaPago { get; set; }

    [Column("nombre", TypeName = "varchar(50)")]
    public string Nombre { get; set; } = null!;
}
