// Generado desde SistemaVentasUnificado.sql (tabla `empleado`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>empleado</c> (módulo RRHH).</summary>
/// <remarks>Reglas de la base: salario &gt;= 0.</remarks>
[Table("empleado")]
public class Empleado
{
    [Key]
    [Column("id_empleado", TypeName = "bigint")]
    public long IdEmpleado { get; set; }

    [Column("id_persona", TypeName = "bigint")]
    public long IdPersona { get; set; }

    [Column("id_cargo", TypeName = "bigint")]
    public long IdCargo { get; set; }

    [Column("id_departamento", TypeName = "bigint")]
    public long IdDepartamento { get; set; }

    [Column("id_horario", TypeName = "bigint")]
    public long? IdHorario { get; set; }

    [Column("codigo_empleado", TypeName = "varchar(30)")]
    public string CodigoEmpleado { get; set; } = null!;

    [Column("fecha_ingreso", TypeName = "date")]
    public DateOnly FechaIngreso { get; set; }

    [Column("salario", TypeName = "decimal(15,2)")]
    public decimal Salario { get; set; }

    [Column("tipo_contrato", TypeName = "varchar(50)")]
    public string? TipoContrato { get; set; }

    [Column("numero_seguro_social", TypeName = "varchar(30)")]
    public string? NumeroSeguroSocial { get; set; }

    [Column("estado", TypeName = "varchar(20)")]
    public string Estado { get; set; } = "ACTIVO";

    [ForeignKey(nameof(IdHorario))]
    public HorarioLaboral? Horario { get; set; }

    [ForeignKey(nameof(IdPersona))]
    public Persona Persona { get; set; } = null!;

    [ForeignKey(nameof(IdCargo))]
    public Cargo Cargo { get; set; } = null!;

    [ForeignKey(nameof(IdDepartamento))]
    public Departamento Departamento { get; set; } = null!;
}
