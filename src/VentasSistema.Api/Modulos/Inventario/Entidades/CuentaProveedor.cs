// Generado desde SistemaVentasUnificado.sql (tabla `cuenta_proveedor`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>cuenta_proveedor</c> (módulo Inventario).</summary>
[Table("cuenta_proveedor")]
public class CuentaProveedor
{
    [Key]
    [Column("id_cuenta_proveedor", TypeName = "bigint")]
    public long IdCuentaProveedor { get; set; }

    [Column("id_proveedor", TypeName = "bigint")]
    public long IdProveedor { get; set; }

    [Column("id_banco", TypeName = "bigint")]
    public long? IdBanco { get; set; }

    [Column("numero_cuenta", TypeName = "varchar(34)")]
    public string NumeroCuenta { get; set; } = null!;

    [ForeignKey(nameof(IdProveedor))]
    public Proveedor Proveedor { get; set; } = null!;

    [ForeignKey(nameof(IdBanco))]
    public Banco? Banco { get; set; }
}
