// Generado desde SistemaVentasUnificado.sql (tabla `asistencia`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>asistencia</c> (módulo RRHH).</summary>
[Table("asistencia")]
public class Asistencia
{
    [Key]
    [Column("id_asistencia", TypeName = "bigint")]
    public long IdAsistencia { get; set; }

    [Column("id_empleado", TypeName = "bigint")]
    public long IdEmpleado { get; set; }

    [Column("fecha", TypeName = "date")]
    public DateOnly Fecha { get; set; }

    [Column("hora_entrada", TypeName = "time")]
    public TimeOnly? HoraEntrada { get; set; }

    [Column("hora_salida", TypeName = "time")]
    public TimeOnly? HoraSalida { get; set; }

    [Column("estado", TypeName = "varchar(30)")]
    public string Estado { get; set; } = null!;

    [ForeignKey(nameof(IdEmpleado))]
    public Empleado Empleado { get; set; } = null!;
}
