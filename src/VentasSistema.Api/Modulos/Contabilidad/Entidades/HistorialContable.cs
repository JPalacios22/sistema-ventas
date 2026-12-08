// Generado desde SistemaVentasUnificado.sql (tabla `historial_contable`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>historial_contable</c> (módulo Contabilidad).</summary>
[Table("historial_contable")]
public class HistorialContable
{
    [Key]
    [Column("id_historial_contable", TypeName = "bigint")]
    public long IdHistorialContable { get; set; }

    [Column("id_usuario", TypeName = "bigint")]
    public long IdUsuario { get; set; }

    [Column("id_operacion", TypeName = "bigint")]
    public long IdOperacion { get; set; }

    [Column("fecha_registro", TypeName = "datetime(6)")]
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    [Column("accion", TypeName = "varchar(100)")]
    public string Accion { get; set; } = null!;

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }

    [ForeignKey(nameof(IdUsuario))]
    public Usuario Usuario { get; set; } = null!;

    [ForeignKey(nameof(IdOperacion))]
    public OperacionContable Operacion { get; set; } = null!;
}
