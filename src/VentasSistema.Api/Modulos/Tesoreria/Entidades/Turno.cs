// Generado desde SistemaVentasUnificado.sql (tabla `turno`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Tesoreria.Entidades;

/// <summary>Tabla <c>turno</c> (módulo Tesoreria).</summary>
/// <remarks>Reglas de la base: hora_cierre is null) or (hora_cierre &gt;= hora_apertura.</remarks>
[Table("turno")]
public class Turno
{
    [Key]
    [Column("id_turno", TypeName = "bigint")]
    public long IdTurno { get; set; }

    [Column("id_caja", TypeName = "bigint")]
    public long IdCaja { get; set; }

    [Column("id_empleado", TypeName = "bigint")]
    public long IdEmpleado { get; set; }

    [Column("hora_apertura", TypeName = "datetime(6)")]
    public DateTime HoraApertura { get; set; } = DateTime.Now;

    [Column("hora_cierre", TypeName = "datetime(6)")]
    public DateTime? HoraCierre { get; set; }

    [ForeignKey(nameof(IdCaja))]
    public Caja Caja { get; set; } = null!;

    [ForeignKey(nameof(IdEmpleado))]
    public Empleado Empleado { get; set; } = null!;
}
