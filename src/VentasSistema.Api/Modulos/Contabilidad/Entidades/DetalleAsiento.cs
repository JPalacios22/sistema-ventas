// Generado desde SistemaVentasUnificado.sql (tabla `detalle_asiento`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>detalle_asiento</c> (módulo Contabilidad).</summary>
/// <remarks>Reglas de la base: debe &gt; 0) and (haber = 0)) or ((haber &gt; 0) and (debe = 0.</remarks>
[Table("detalle_asiento")]
public class DetalleAsiento
{
    [Key]
    [Column("id_detalle_asiento", TypeName = "bigint")]
    public long IdDetalleAsiento { get; set; }

    [Column("id_asiento", TypeName = "bigint")]
    public long IdAsiento { get; set; }

    [Column("id_cuenta", TypeName = "bigint")]
    public long IdCuenta { get; set; }

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }

    [Column("debe", TypeName = "decimal(15,2)")]
    public decimal Debe { get; set; }

    [Column("haber", TypeName = "decimal(15,2)")]
    public decimal Haber { get; set; }

    [ForeignKey(nameof(IdAsiento))]
    public AsientoContable Asiento { get; set; } = null!;

    [ForeignKey(nameof(IdCuenta))]
    public CuentaContable Cuenta { get; set; } = null!;
}
