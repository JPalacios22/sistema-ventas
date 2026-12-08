// Generado desde SistemaVentasUnificado.sql (tabla `categoria_cliente`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Clientes.Entidades;

/// <summary>Tabla <c>categoria_cliente</c> (módulo Clientes).</summary>
/// <remarks>Reglas de la base: puntos_requeridos &gt;= 0.</remarks>
[Table("categoria_cliente")]
public class CategoriaCliente
{
    [Key]
    [Column("id_categoria_cliente", TypeName = "bigint")]
    public long IdCategoriaCliente { get; set; }

    [Column("nombre_categoria", TypeName = "varchar(50)")]
    public string NombreCategoria { get; set; } = null!;

    [Column("porcentaje_descuento_base", TypeName = "decimal(5,2)")]
    public decimal PorcentajeDescuentoBase { get; set; }

    [Column("puntos_requeridos", TypeName = "int")]
    public int PuntosRequeridos { get; set; }

    [Column("descripcion", TypeName = "varchar(200)")]
    public string? Descripcion { get; set; }
}
