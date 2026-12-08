// Generado desde SistemaVentasUnificado.sql (tabla `factura_receptor`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Facturacion.Entidades;

/// <summary>Tabla <c>factura_receptor</c> (módulo Facturacion).</summary>
[Table("factura_receptor")]
public class FacturaReceptor
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("id_factura", TypeName = "bigint")]
    public long IdFactura { get; set; }

    [Column("tipo_identificacion", TypeName = "varchar(20)")]
    public string TipoIdentificacion { get; set; } = null!;

    [Column("numero_identificacion", TypeName = "varchar(20)")]
    public string NumeroIdentificacion { get; set; } = null!;

    [Column("nombre_razon_social", TypeName = "varchar(250)")]
    public string NombreRazonSocial { get; set; } = null!;

    [Column("direccion", TypeName = "varchar(250)")]
    public string? Direccion { get; set; }

    [Column("telefono", TypeName = "varchar(25)")]
    public string? Telefono { get; set; }

    [Column("correo", TypeName = "varchar(150)")]
    public string? Correo { get; set; }

    [ForeignKey(nameof(IdFactura))]
    public Factura Factura { get; set; } = null!;
}
