// Generado desde SistemaVentasUnificado.sql (tabla `factura`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Facturacion.Entidades;

/// <summary>Tabla <c>factura</c> (módulo Facturacion).</summary>
[Table("factura")]
public class Factura
{
    [Key]
    [Column("id_factura", TypeName = "bigint")]
    public long IdFactura { get; set; }

    [Column("id_venta", TypeName = "bigint")]
    public long IdVenta { get; set; }

    [Column("id_negocio", TypeName = "bigint")]
    public long IdNegocio { get; set; }

    [Column("id_encargado", TypeName = "bigint")]
    public long IdEncargado { get; set; }

    [Column("fecha_emision", TypeName = "datetime(6)")]
    public DateTime FechaEmision { get; set; } = DateTime.Now;

    [Column("numero_comprobante", TypeName = "varchar(50)")]
    public string NumeroComprobante { get; set; } = null!;

    /// <summary>Valores: EMITIDA, ANULADA.</summary>
    [Column("estado_factura", TypeName = "varchar(20)")]
    public string EstadoFactura { get; set; } = "EMITIDA";

    [ForeignKey(nameof(IdVenta))]
    public Venta Venta { get; set; } = null!;

    [ForeignKey(nameof(IdNegocio))]
    public Negocio Negocio { get; set; } = null!;

    [ForeignKey(nameof(IdEncargado))]
    public Empleado Encargado { get; set; } = null!;
}
