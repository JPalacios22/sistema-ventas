// Generado desde SistemaVentasUnificado.sql (tabla `caja_cuenta_contable`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>caja_cuenta_contable</c> (módulo Contabilidad).</summary>
[Table("caja_cuenta_contable")]
public class CajaCuentaContable
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("id_caja", TypeName = "bigint")]
    public long IdCaja { get; set; }

    [Column("id_cuenta", TypeName = "bigint")]
    public long IdCuenta { get; set; }

    [ForeignKey(nameof(IdCaja))]
    public Caja Caja { get; set; } = null!;

    [ForeignKey(nameof(IdCuenta))]
    public CuentaContable Cuenta { get; set; } = null!;
}
