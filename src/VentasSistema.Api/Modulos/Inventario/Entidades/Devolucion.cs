// Generado desde SistemaVentasUnificado.sql (tabla `devolucion`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>devolucion</c> (módulo Inventario).</summary>
[Table("devolucion")]
public class Devolucion
{
    [Key]
    [Column("id_devolucion", TypeName = "bigint")]
    public long IdDevolucion { get; set; }

    [Column("id_usuario_registra", TypeName = "bigint")]
    public long IdUsuarioRegistra { get; set; }

    [Column("id_usuario_aprueba", TypeName = "bigint")]
    public long? IdUsuarioAprueba { get; set; }

    [Column("id_venta", TypeName = "bigint")]
    public long? IdVenta { get; set; }

    [Column("id_garantia", TypeName = "bigint")]
    public long? IdGarantia { get; set; }

    [Column("tipo_devolucion", TypeName = "varchar(20)")]
    public string? TipoDevolucion { get; set; }

    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "PENDIENTE";

    [Column("motivo", TypeName = "varchar(255)")]
    public string? Motivo { get; set; }

    [Column("fecha_devolucion", TypeName = "datetime(6)")]
    public DateTime FechaDevolucion { get; set; } = DateTime.Now;

    [ForeignKey(nameof(IdUsuarioRegistra))]
    public Usuario UsuarioRegistra { get; set; } = null!;

    [ForeignKey(nameof(IdUsuarioAprueba))]
    public Usuario? UsuarioAprueba { get; set; }

    [ForeignKey(nameof(IdVenta))]
    public Venta? Venta { get; set; }

    [ForeignKey(nameof(IdGarantia))]
    public Garantia? Garantia { get; set; }

    [InverseProperty(nameof(DetalleDevolucion.Devolucion))]
    public List<DetalleDevolucion> Detalles { get; set; } = [];
}
