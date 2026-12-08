// Generado desde SistemaVentasUnificado.sql (tabla `caja`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Tesoreria.Entidades;

/// <summary>Tabla <c>caja</c> (módulo Tesoreria).</summary>
/// <remarks>Reglas de la base: saldo_inicial &gt;= 0.</remarks>
[Table("caja")]
public class Caja
{
    [Key]
    [Column("id_caja", TypeName = "bigint")]
    public long IdCaja { get; set; }

    [Column("nombre_caja", TypeName = "varchar(100)")]
    public string NombreCaja { get; set; } = null!;

    [Column("estado", TypeName = "varchar(7)")]
    public string Estado { get; set; } = "ABIERTA";

    [Column("saldo_inicial", TypeName = "decimal(15,2)")]
    public decimal SaldoInicial { get; set; }
}
