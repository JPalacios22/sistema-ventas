// Generado desde SistemaVentasUnificado.sql (tabla `factura_emisor`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Facturacion.Entidades;

/// <summary>Tabla <c>factura_emisor</c> (módulo Facturacion).</summary>
[Table("factura_emisor")]
public class FacturaEmisor
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("id_factura", TypeName = "bigint")]
    public long IdFactura { get; set; }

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

    [ForeignKey(nameof(IdFactura))]
    public Factura Factura { get; set; } = null!;
}
