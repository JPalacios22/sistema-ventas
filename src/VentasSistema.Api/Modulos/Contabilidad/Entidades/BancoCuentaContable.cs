// Generado desde SistemaVentasUnificado.sql (tabla `banco_cuenta_contable`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>banco_cuenta_contable</c> (módulo Contabilidad).</summary>
[Table("banco_cuenta_contable")]
public class BancoCuentaContable
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("id_cuenta_bancaria", TypeName = "bigint")]
    public long IdCuentaBancaria { get; set; }

    [Column("id_cuenta", TypeName = "bigint")]
    public long IdCuenta { get; set; }

    [ForeignKey(nameof(IdCuentaBancaria))]
    public CuentaBancaria CuentaBancaria { get; set; } = null!;

    [ForeignKey(nameof(IdCuenta))]
    public CuentaContable Cuenta { get; set; } = null!;
}
