// Generado desde SistemaVentasUnificado.sql (tabla `asiento_contable`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>asiento_contable</c> (módulo Contabilidad).</summary>
[Table("asiento_contable")]
public class AsientoContable
{
    [Key]
    [Column("id_asiento_contable", TypeName = "bigint")]
    public long IdAsientoContable { get; set; }

    [Column("id_operacion", TypeName = "bigint")]
    public long IdOperacion { get; set; }

    [Column("fecha", TypeName = "date")]
    public DateOnly Fecha { get; set; }

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }

    /// <summary>Valores: BORRADOR, CONTABILIZADO.</summary>
    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "BORRADOR";

    [ForeignKey(nameof(IdOperacion))]
    public OperacionContable Operacion { get; set; } = null!;

    [InverseProperty(nameof(DetalleAsiento.Asiento))]
    public List<DetalleAsiento> Detalles { get; set; } = [];
}
