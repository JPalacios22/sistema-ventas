// Generado desde SistemaVentasUnificado.sql (tabla `cliente`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Clientes.Entidades;

/// <summary>Tabla <c>cliente</c> (módulo Clientes).</summary>
/// <remarks>Reglas de la base: limite_credito &gt;= 0.</remarks>
[Table("cliente")]
public class Cliente
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("id_cliente", TypeName = "bigint")]
    public long IdCliente { get; set; }

    [Column("id_categoria_cliente", TypeName = "bigint")]
    public long IdCategoriaCliente { get; set; }

    [Column("id_empleado_asociado", TypeName = "bigint")]
    public long? IdEmpleadoAsociado { get; set; }

    [Column("id_proveedor_asociado", TypeName = "bigint")]
    public long? IdProveedorAsociado { get; set; }

    [Column("puntos_acumulados", TypeName = "int")]
    public int PuntosAcumulados { get; set; }

    [Column("limite_credito", TypeName = "decimal(15,2)")]
    public decimal LimiteCredito { get; set; }

    [Column("preferencia_contacto", TypeName = "varchar(30)")]
    public string? PreferenciaContacto { get; set; }

    [Column("fecha_nacimiento", TypeName = "date")]
    public DateOnly? FechaNacimiento { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Persona Persona { get; set; } = null!;

    [ForeignKey(nameof(IdEmpleadoAsociado))]
    public Empleado? EmpleadoAsociado { get; set; }

    [ForeignKey(nameof(IdProveedorAsociado))]
    public Proveedor? ProveedorAsociado { get; set; }

    [ForeignKey(nameof(IdCategoriaCliente))]
    public CategoriaCliente CategoriaCliente { get; set; } = null!;
}
