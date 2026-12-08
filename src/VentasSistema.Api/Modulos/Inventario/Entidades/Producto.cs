// Generado desde SistemaVentasUnificado.sql (tabla `producto`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>producto</c> (módulo Inventario).</summary>
/// <remarks>Reglas de la base: tasa_iva between 0 and 100.</remarks>
[Table("producto")]
public class Producto
{
    [Key]
    [Column("id_producto", TypeName = "bigint")]
    public long IdProducto { get; set; }

    [Column("codigo_sku", TypeName = "varchar(50)")]
    public string CodigoSku { get; set; } = null!;

    [Column("nombre", TypeName = "varchar(150)")]
    public string Nombre { get; set; } = null!;

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }

    [Column("tipo", TypeName = "varchar(10)")]
    public string Tipo { get; set; } = "BIEN";

    [Column("precio_unitario", TypeName = "decimal(15,2)")]
    public decimal PrecioUnitario { get; set; }

    [Column("costo_unitario", TypeName = "decimal(15,2)")]
    public decimal CostoUnitario { get; set; }

    [Column("tasa_iva", TypeName = "decimal(5,2)")]
    public decimal TasaIva { get; set; }

    [Column("esta_activo", TypeName = "tinyint(1)")]
    public bool EstaActivo { get; set; } = true;
}
