// Generado desde SistemaVentasUnificado.sql (tabla `configuracion_venta`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>configuracion_venta</c> (módulo Contabilidad).</summary>
[Table("configuracion_venta")]
public class ConfiguracionVenta
{
    [Key]
    [Column("id_configuracion_venta", TypeName = "bigint")]
    public long IdConfiguracionVenta { get; set; }

    [Column("id_negocio", TypeName = "bigint")]
    public long IdNegocio { get; set; }

    [Column("id_cuenta_cxc", TypeName = "bigint")]
    public long IdCuentaCxc { get; set; }

    [Column("id_cuenta_ingreso", TypeName = "bigint")]
    public long IdCuentaIngreso { get; set; }

    [Column("id_cuenta_iva", TypeName = "bigint")]
    public long IdCuentaIva { get; set; }

    [Column("id_cuenta_costo", TypeName = "bigint")]
    public long IdCuentaCosto { get; set; }

    [Column("id_cuenta_inventario", TypeName = "bigint")]
    public long IdCuentaInventario { get; set; }

    [ForeignKey(nameof(IdNegocio))]
    public Negocio Negocio { get; set; } = null!;

    [ForeignKey(nameof(IdCuentaCxc))]
    public CuentaContable CuentaCxc { get; set; } = null!;

    [ForeignKey(nameof(IdCuentaIngreso))]
    public CuentaContable CuentaIngreso { get; set; } = null!;

    [ForeignKey(nameof(IdCuentaIva))]
    public CuentaContable CuentaIva { get; set; } = null!;

    [ForeignKey(nameof(IdCuentaCosto))]
    public CuentaContable CuentaCosto { get; set; } = null!;

    [ForeignKey(nameof(IdCuentaInventario))]
    public CuentaContable CuentaInventario { get; set; } = null!;
}
