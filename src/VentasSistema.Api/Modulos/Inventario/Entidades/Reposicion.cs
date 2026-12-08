// Generado desde SistemaVentasUnificado.sql (tabla `reposicion`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Inventario.Entidades;

/// <summary>Tabla <c>reposicion</c> (módulo Inventario).</summary>
[Table("reposicion")]
public class Reposicion
{
    [Key]
    [Column("id_reposicion", TypeName = "bigint")]
    public long IdReposicion { get; set; }

    [Column("id_usuario_solicita", TypeName = "bigint")]
    public long IdUsuarioSolicita { get; set; }

    [Column("id_usuario_aprueba", TypeName = "bigint")]
    public long? IdUsuarioAprueba { get; set; }

    [Column("id_proveedor", TypeName = "bigint")]
    public long? IdProveedor { get; set; }

    [Column("fecha_solicitud", TypeName = "datetime(6)")]
    public DateTime FechaSolicitud { get; set; } = DateTime.Now;

    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "PENDIENTE";

    [Column("observacion", TypeName = "varchar(255)")]
    public string? Observacion { get; set; }

    [ForeignKey(nameof(IdUsuarioSolicita))]
    public Usuario UsuarioSolicita { get; set; } = null!;

    [ForeignKey(nameof(IdUsuarioAprueba))]
    public Usuario? UsuarioAprueba { get; set; }

    [ForeignKey(nameof(IdProveedor))]
    public Proveedor? Proveedor { get; set; }

    [InverseProperty(nameof(DetalleReposicion.Reposicion))]
    public List<DetalleReposicion> Detalles { get; set; } = [];
}
