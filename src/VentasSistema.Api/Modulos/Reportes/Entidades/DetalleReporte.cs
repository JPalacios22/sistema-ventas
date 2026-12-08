// Generado desde SistemaVentasUnificado.sql (tabla `detalle_reporte`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Reportes.Entidades;

/// <summary>Tabla <c>detalle_reporte</c> (módulo Reportes).</summary>
[Table("detalle_reporte")]
public class DetalleReporte
{
    [Key]
    [Column("id_detalle_reporte", TypeName = "bigint")]
    public long IdDetalleReporte { get; set; }

    [Column("id_reporte", TypeName = "bigint")]
    public long IdReporte { get; set; }

    [Column("id_kardex", TypeName = "bigint")]
    public long? IdKardex { get; set; }

    [Column("id_operacion_contab", TypeName = "bigint")]
    public long? IdOperacionContab { get; set; }

    [Column("id_historial_contab", TypeName = "bigint")]
    public long? IdHistorialContab { get; set; }

    [Column("id_venta", TypeName = "bigint")]
    public long? IdVenta { get; set; }

    [Column("id_factura", TypeName = "bigint")]
    public long? IdFactura { get; set; }

    [Column("id_cliente", TypeName = "bigint")]
    public long? IdCliente { get; set; }

    [Column("id_caja", TypeName = "bigint")]
    public long? IdCaja { get; set; }

    [Column("codigo_referencia", TypeName = "varchar(50)")]
    public string? CodigoReferencia { get; set; }

    [Column("descripcion_movimiento", TypeName = "varchar(255)")]
    public string DescripcionMovimiento { get; set; } = null!;

    [Column("cantidad", TypeName = "int")]
    public int Cantidad { get; set; }

    [Column("valor_total", TypeName = "decimal(15,2)")]
    public decimal ValorTotal { get; set; }

    [ForeignKey(nameof(IdReporte))]
    public Reporte Reporte { get; set; } = null!;

    [ForeignKey(nameof(IdKardex))]
    public Kardex? Kardex { get; set; }

    [ForeignKey(nameof(IdOperacionContab))]
    public OperacionContable? OperacionContab { get; set; }

    [ForeignKey(nameof(IdHistorialContab))]
    public HistorialContable? HistorialContab { get; set; }

    [ForeignKey(nameof(IdVenta))]
    public Venta? Venta { get; set; }

    [ForeignKey(nameof(IdFactura))]
    public Factura? Factura { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }

    [ForeignKey(nameof(IdCaja))]
    public Caja? Caja { get; set; }
}
