// Generado desde SistemaVentasUnificado.sql (tabla `proyeccion_flujo`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Tesoreria.Entidades;

/// <summary>Tabla <c>proyeccion_flujo</c> (módulo Tesoreria).</summary>
[Table("proyeccion_flujo")]
public class ProyeccionFlujo
{
    [Key]
    [Column("id_proyeccion_flujo", TypeName = "bigint")]
    public long IdProyeccionFlujo { get; set; }

    [Column("periodo", TypeName = "date")]
    public DateOnly Periodo { get; set; }

    [Column("liquidez_proyectada", TypeName = "decimal(15,2)")]
    public decimal LiquidezProyectada { get; set; }

    [Column("id_caja", TypeName = "bigint")]
    public long? IdCaja { get; set; }

    [Column("id_cuenta_bancaria", TypeName = "bigint")]
    public long? IdCuentaBancaria { get; set; }

    [Column("id_cartera", TypeName = "bigint")]
    public long? IdCartera { get; set; }

    [Column("id_factura", TypeName = "bigint")]
    public long? IdFactura { get; set; }

    [Column("id_historial", TypeName = "bigint")]
    public long? IdHistorial { get; set; }

    [Column("id_asiento", TypeName = "bigint")]
    public long? IdAsiento { get; set; }

    [ForeignKey(nameof(IdCaja))]
    public Caja? Caja { get; set; }

    [ForeignKey(nameof(IdCuentaBancaria))]
    public CuentaBancaria? CuentaBancaria { get; set; }

    [ForeignKey(nameof(IdCartera))]
    public CarteraCobranza? Cartera { get; set; }

    [ForeignKey(nameof(IdFactura))]
    public Factura? Factura { get; set; }

    [ForeignKey(nameof(IdHistorial))]
    public HistorialContable? Historial { get; set; }

    [ForeignKey(nameof(IdAsiento))]
    public AsientoContable? Asiento { get; set; }
}
