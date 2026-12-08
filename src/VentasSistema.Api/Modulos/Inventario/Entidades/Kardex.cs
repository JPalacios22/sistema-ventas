// Generado desde SistemaVentasUnificado.sql (tabla `kardex`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>kardex</c> (módulo Inventario).</summary>
[Table("kardex")]
public class Kardex
{
    [Key]
    [Column("id_kardex", TypeName = "bigint")]
    public long IdKardex { get; set; }

    [Column("id_producto", TypeName = "bigint")]
    public long IdProducto { get; set; }

    [Column("id_almacen", TypeName = "bigint")]
    public long IdAlmacen { get; set; }

    [Column("id_usuario_creador", TypeName = "bigint")]
    public long IdUsuarioCreador { get; set; }

    [Column("fecha_apertura", TypeName = "datetime(6)")]
    public DateTime FechaApertura { get; set; } = DateTime.Now;

    [ForeignKey(nameof(IdProducto))]
    public Producto Producto { get; set; } = null!;

    [ForeignKey(nameof(IdAlmacen))]
    public Almacen Almacen { get; set; } = null!;

    [ForeignKey(nameof(IdUsuarioCreador))]
    public Usuario UsuarioCreador { get; set; } = null!;
}
