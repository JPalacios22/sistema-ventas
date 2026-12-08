// Generado desde SistemaVentasUnificado.sql (tabla `negocio`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Facturacion.Entidades;

/// <summary>Tabla <c>negocio</c> (módulo Facturacion).</summary>
[Table("negocio")]
public class Negocio
{
    [Key]
    [Column("id_negocio", TypeName = "bigint")]
    public long IdNegocio { get; set; }

    [Column("ruc", TypeName = "varchar(13)")]
    public string Ruc { get; set; } = null!;

    [Column("razon_social", TypeName = "varchar(150)")]
    public string RazonSocial { get; set; } = null!;

    [Column("direccion_matriz", TypeName = "varchar(250)")]
    public string DireccionMatriz { get; set; } = null!;

    [Column("telefono_contacto", TypeName = "varchar(25)")]
    public string? TelefonoContacto { get; set; }

    [Column("correo_institucional", TypeName = "varchar(150)")]
    public string? CorreoInstitucional { get; set; }
}
