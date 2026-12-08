// Generado desde SistemaVentasUnificado.sql (tabla `persona`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Clientes.Entidades;

/// <summary>Tabla <c>persona</c> (módulo Clientes).</summary>
[Table("persona")]
public class Persona
{
    [Key]
    [Column("id_persona", TypeName = "bigint")]
    public long IdPersona { get; set; }

    [Column("tipo_identificacion", TypeName = "varchar(20)")]
    public string TipoIdentificacion { get; set; } = null!;

    [Column("numero_identificacion", TypeName = "varchar(20)")]
    public string NumeroIdentificacion { get; set; } = null!;

    [Column("nombres_razon_social", TypeName = "varchar(150)")]
    public string NombresRazonSocial { get; set; } = null!;

    [Column("apellidos", TypeName = "varchar(100)")]
    public string? Apellidos { get; set; }

    [Column("correo", TypeName = "varchar(150)")]
    public string? Correo { get; set; }

    [Column("telefono", TypeName = "varchar(25)")]
    public string? Telefono { get; set; }

    [Column("direccion", TypeName = "varchar(250)")]
    public string? Direccion { get; set; }

    [Column("activo", TypeName = "tinyint(1)")]
    public bool Activo { get; set; } = true;

    [Column("fecha_registro", TypeName = "datetime(6)")]
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    [Column("fecha_actualizacion", TypeName = "datetime(6)")]
    public DateTime FechaActualizacion { get; set; } = DateTime.Now;
}
