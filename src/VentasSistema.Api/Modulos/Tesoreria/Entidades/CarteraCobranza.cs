// Generado desde SistemaVentasUnificado.sql (tabla `cartera_cobranza`). Si la base cambia, actualiza este archivo a mano.
namespace VentasSistema.Api.Modulos.Tesoreria.Entidades;

/// <summary>Tabla <c>cartera_cobranza</c> (módulo Tesoreria).</summary>
[Table("cartera_cobranza")]
public class CarteraCobranza
{
    [Key]
    [Column("id_cartera_cobranza", TypeName = "bigint")]
    public long IdCarteraCobranza { get; set; }

    [Column("id_cuenta_cobrar", TypeName = "bigint")]
    public long IdCuentaCobrar { get; set; }

    /// <summary>Valores: BAJO, MEDIO, ALTO, CRITICO.</summary>
    [Column("nivel_riesgo", TypeName = "varchar(7)")]
    public string NivelRiesgo { get; set; } = "BAJO";

    [ForeignKey(nameof(IdCuentaCobrar))]
    public CuentaPorCobrar CuentaCobrar { get; set; } = null!;
}
