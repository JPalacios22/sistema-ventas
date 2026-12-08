// Generado desde SistemaVentasUnificado.sql (tabla `plan_cuenta`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>plan_cuenta</c> (módulo Contabilidad).</summary>
[Table("plan_cuenta")]
public class PlanCuenta
{
    [Key]
    [Column("id_plan_cuenta", TypeName = "bigint")]
    public long IdPlanCuenta { get; set; }

    [Column("id_configuracion", TypeName = "bigint")]
    public long IdConfiguracion { get; set; }

    [Column("nombre", TypeName = "varchar(120)")]
    public string Nombre { get; set; } = null!;

    [Column("descripcion", TypeName = "text")]
    public string? Descripcion { get; set; }

    [Column("estado", TypeName = "tinyint(1)")]
    public bool Estado { get; set; } = true;

    [ForeignKey(nameof(IdConfiguracion))]
    public ConfiguracionContable Configuracion { get; set; } = null!;
}
