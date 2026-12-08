// Generado desde SistemaVentasUnificado.sql (tabla `pago`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Tesoreria.Entidades;

/// <summary>Tabla <c>pago</c> (módulo Tesoreria).</summary>
[Table("pago")]
public class Pago
{
    [Key]
    [Column("id_pago", TypeName = "bigint")]
    public long IdPago { get; set; }

    [Column("id_factura", TypeName = "bigint")]
    public long IdFactura { get; set; }

    [Column("id_forma_pago", TypeName = "bigint")]
    public long IdFormaPago { get; set; }

    [Column("fecha_hora_pago", TypeName = "datetime(6)")]
    public DateTime FechaHoraPago { get; set; } = DateTime.Now;

    [Column("referencia_bancaria", TypeName = "varchar(100)")]
    public string? ReferenciaBancaria { get; set; }

    [ForeignKey(nameof(IdFactura))]
    public Factura Factura { get; set; } = null!;

    [ForeignKey(nameof(IdFormaPago))]
    public FormaPago FormaPago { get; set; } = null!;
}
