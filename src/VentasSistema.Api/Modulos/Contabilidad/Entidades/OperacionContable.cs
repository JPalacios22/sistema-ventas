// Generado desde SistemaVentasUnificado.sql (tabla `operacion_contable`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>operacion_contable</c> (módulo Contabilidad).</summary>
/// <remarks>Reglas de la base: monto &gt;= 0.</remarks>
[Table("operacion_contable")]
public class OperacionContable
{
    [Key]
    [Column("id_operacion_contable", TypeName = "bigint")]
    public long IdOperacionContable { get; set; }

    [Column("id_periodo", TypeName = "bigint")]
    public long IdPeriodo { get; set; }

    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("fecha", TypeName = "date")]
    public DateOnly Fecha { get; set; }

    [Column("tipo_operacion", TypeName = "varchar(50)")]
    public string TipoOperacion { get; set; } = null!;

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }

    [Column("monto", TypeName = "decimal(15,2)")]
    public decimal Monto { get; set; }

    [Column("id_factura", TypeName = "bigint")]
    public long? IdFactura { get; set; }

    [Column("id_nomina", TypeName = "bigint")]
    public long? IdNomina { get; set; }

    [Column("id_kardex", TypeName = "bigint")]
    public long? IdKardex { get; set; }

    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "BORRADOR";

    [ForeignKey(nameof(IdPeriodo))]
    public PeriodoContable Periodo { get; set; } = null!;

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;

    [ForeignKey(nameof(IdFactura))]
    public Factura? Factura { get; set; }

    [ForeignKey(nameof(IdNomina))]
    public NominaEmpleado? Nomina { get; set; }

    [ForeignKey(nameof(IdKardex))]
    public Kardex? Kardex { get; set; }
}
