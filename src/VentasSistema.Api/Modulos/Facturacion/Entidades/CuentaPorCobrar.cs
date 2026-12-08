// Generado desde SistemaVentasUnificado.sql (tabla `cuenta_por_cobrar`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Facturacion.Entidades;

/// <summary>Tabla <c>cuenta_por_cobrar</c> (módulo Facturacion).</summary>
[Table("cuenta_por_cobrar")]
public class CuentaPorCobrar
{
    [Key]
    [Column("id_cuenta_por_cobrar", TypeName = "bigint")]
    public long IdCuentaPorCobrar { get; set; }

    [Column("id_factura", TypeName = "bigint")]
    public long IdFactura { get; set; }

    [Column("fecha_vencimiento", TypeName = "date")]
    public DateOnly FechaVencimiento { get; set; }

    [ForeignKey(nameof(IdFactura))]
    public Factura Factura { get; set; } = null!;
}
