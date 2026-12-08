// Generado desde SistemaVentasUnificado.sql (tabla `horario_dia`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.RRHH.Entidades;

/// <summary>Tabla <c>horario_dia</c> (módulo RRHH).</summary>
/// <remarks>Reglas de la base: dia_semana between 1 and 7.</remarks>
[PrimaryKey(nameof(IdHorario), nameof(DiaSemana))]
[Table("horario_dia")]
public class HorarioDia
{
    [Column("id_horario", TypeName = "bigint")]
    public long IdHorario { get; set; }

    [Column("dia_semana", TypeName = "tinyint")]
    public sbyte DiaSemana { get; set; }

    [ForeignKey(nameof(IdHorario))]
    public HorarioLaboral Horario { get; set; } = null!;
}
