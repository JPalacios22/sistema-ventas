// Generado: tablas del módulo Tesoreria. Agrega aquí los DbSet de tu módulo; no toques los de otros.
namespace VentasSistema.Api.Compartido;

public partial class SistemaVentasDbContext
{
    public DbSet<Caja> Cajas => Set<Caja>();
    public DbSet<Turno> Turnos => Set<Turno>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<MovimientoDinero> MovimientosDinero => Set<MovimientoDinero>();
    public DbSet<CarteraCobranza> CarterasCobranza => Set<CarteraCobranza>();
    public DbSet<Banco> Bancos => Set<Banco>();
    public DbSet<CuentaBancaria> CuentasBancarias => Set<CuentaBancaria>();
    public DbSet<ProyeccionFlujo> ProyeccionesFlujo => Set<ProyeccionFlujo>();
    public DbSet<FormaPago> FormasPago => Set<FormaPago>();
}
