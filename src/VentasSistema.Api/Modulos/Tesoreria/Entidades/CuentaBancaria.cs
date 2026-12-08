// Generado desde SistemaVentasUnificado.sql (tabla `cuenta_bancaria`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Tesoreria.Entidades;

/// <summary>Tabla <c>cuenta_bancaria</c> (módulo Tesoreria).</summary>
/// <remarks>Reglas de la base: saldo_inicial &gt;= 0.</remarks>
[Table("cuenta_bancaria")]
public class CuentaBancaria
{
    [Key]
    [Column("id_cuenta_bancaria", TypeName = "bigint")]
    public long IdCuentaBancaria { get; set; }

    [Column("numero_cuenta", TypeName = "varchar(34)")]
    public string NumeroCuenta { get; set; } = null!;

    [Column("id_banco", TypeName = "bigint")]
    public long IdBanco { get; set; }

    [Column("saldo_inicial", TypeName = "decimal(15,2)")]
    public decimal SaldoInicial { get; set; }

    [ForeignKey(nameof(IdBanco))]
    public Banco Banco { get; set; } = null!;
}
