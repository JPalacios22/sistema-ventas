// Generado desde SistemaVentasUnificado.sql (tabla `horario_laboral`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>horario_laboral</c> (módulo RRHH).</summary>
[Table("horario_laboral")]
public class HorarioLaboral
{
    [Key]
    [Column("id_horario_laboral", TypeName = "bigint")]
    public long IdHorarioLaboral { get; set; }

    [Column("hora_entrada", TypeName = "time")]
    public TimeOnly HoraEntrada { get; set; }

    [Column("hora_salida", TypeName = "time")]
    public TimeOnly HoraSalida { get; set; }

    [InverseProperty(nameof(HorarioDia.Horario))]
    public List<HorarioDia> Dias { get; set; } = [];
}
