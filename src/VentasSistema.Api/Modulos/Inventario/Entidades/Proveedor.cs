// Generado desde SistemaVentasUnificado.sql (tabla `proveedor`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>proveedor</c> (módulo Inventario).</summary>
/// <remarks>Reglas de la base: dias_credito &gt;= 0.</remarks>
[Table("proveedor")]
public class Proveedor
{
    [Key]
    [Column("id_proveedor", TypeName = "bigint")]
    public long IdProveedor { get; set; }

    [Column("id_persona", TypeName = "bigint")]
    public long IdPersona { get; set; }

    [Column("nombre_empresa_comercial", TypeName = "varchar(150)")]
    public string NombreEmpresaComercial { get; set; } = null!;

    [Column("nombre_contacto", TypeName = "varchar(100)")]
    public string? NombreContacto { get; set; }

    [Column("rubro_actividad", TypeName = "varchar(100)")]
    public string? RubroActividad { get; set; }

    [Column("dias_credito", TypeName = "int")]
    public int DiasCredito { get; set; }

    [Column("sitio_web", TypeName = "varchar(200)")]
    public string? SitioWeb { get; set; }

    [ForeignKey(nameof(IdPersona))]
    public Persona Persona { get; set; } = null!;
}
