// Generado desde SistemaVentasUnificado.sql (tabla `almacen`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>almacen</c> (módulo Inventario).</summary>
[Table("almacen")]
public class Almacen
{
    [Key]
    [Column("id_almacen", TypeName = "bigint")]
    public long IdAlmacen { get; set; }

    [Column("codigo", TypeName = "varchar(30)")]
    public string Codigo { get; set; } = null!;

    [Column("nombre", TypeName = "varchar(100)")]
    public string Nombre { get; set; } = null!;

    [Column("direccion", TypeName = "varchar(250)")]
    public string? Direccion { get; set; }

    [Column("activo", TypeName = "tinyint(1)")]
    public bool Activo { get; set; } = true;
}
