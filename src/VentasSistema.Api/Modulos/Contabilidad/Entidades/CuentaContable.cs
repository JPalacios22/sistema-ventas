// Generado desde SistemaVentasUnificado.sql (tabla `cuenta_contable`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Contabilidad.Entidades;

/// <summary>Tabla <c>cuenta_contable</c> (módulo Contabilidad).</summary>
[Table("cuenta_contable")]
public class CuentaContable
{
    [Key]
    [Column("id_cuenta_contable", TypeName = "bigint")]
    public long IdCuentaContable { get; set; }

    [Column("id_plan", TypeName = "bigint")]
    public long IdPlan { get; set; }

    [Column("id_cuenta_padre", TypeName = "bigint")]
    public long? IdCuentaPadre { get; set; }

    [Column("codigo", TypeName = "varchar(30)")]
    public string Codigo { get; set; } = null!;

    [Column("nombre", TypeName = "varchar(120)")]
    public string Nombre { get; set; } = null!;

    [Column("tipo", TypeName = "varchar(30)")]
    public string Tipo { get; set; } = null!;

    [Column("naturaleza", TypeName = "varchar(20)")]
    public string Naturaleza { get; set; } = null!;

    [Column("estado", TypeName = "tinyint(1)")]
    public bool Estado { get; set; } = true;

    [ForeignKey(nameof(IdPlan))]
    public PlanCuenta Plan { get; set; } = null!;
}
