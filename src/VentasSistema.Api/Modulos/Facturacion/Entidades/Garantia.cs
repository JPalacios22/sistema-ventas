// Generado desde SistemaVentasUnificado.sql (tabla `garantia`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Facturacion.Entidades;

/// <summary>Tabla <c>garantia</c> (módulo Facturacion).</summary>
/// <remarks>Reglas de la base: fecha_expiracion &gt;= fecha_inicio_vigencia.</remarks>
[Table("garantia")]
public class Garantia
{
    [Key]
    [Column("id_garantia", TypeName = "bigint")]
    public long IdGarantia { get; set; }

    [Column("id_factura", TypeName = "bigint")]
    public long IdFactura { get; set; }

    [Column("fecha_inicio_vigencia", TypeName = "date")]
    public DateOnly FechaInicioVigencia { get; set; }

    [Column("fecha_expiracion", TypeName = "date")]
    public DateOnly FechaExpiracion { get; set; }

    [Column("codigo_garantia", TypeName = "varchar(50)")]
    public string CodigoGarantia { get; set; } = null!;

    [Column("terminos_condiciones", TypeName = "text")]
    public string TerminosCondiciones { get; set; } = null!;

    [ForeignKey(nameof(IdFactura))]
    public Factura Factura { get; set; } = null!;
}
