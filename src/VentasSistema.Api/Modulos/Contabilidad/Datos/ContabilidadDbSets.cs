// Generado: tablas del módulo Contabilidad. Agrega aquí los DbSet de tu módulo; no toques los de otros.
namespace VentasSistema.Api.Compartido;

public partial class SistemaVentasDbContext
{
    public DbSet<ConfiguracionContable> ConfiguracionesContables => Set<ConfiguracionContable>();
    public DbSet<PlanCuenta> PlanesCuenta => Set<PlanCuenta>();
    public DbSet<CuentaContable> CuentasContables => Set<CuentaContable>();
    public DbSet<PeriodoContable> PeriodosContables => Set<PeriodoContable>();
    public DbSet<OperacionContable> OperacionesContables => Set<OperacionContable>();
    public DbSet<AsientoContable> AsientosContables => Set<AsientoContable>();
    public DbSet<DetalleAsiento> DetallesAsiento => Set<DetalleAsiento>();
    public DbSet<MovimientoContable> MovimientosContables => Set<MovimientoContable>();
    public DbSet<HistorialContable> HistorialContable => Set<HistorialContable>();
    public DbSet<ConfiguracionVenta> ConfiguracionesVenta => Set<ConfiguracionVenta>();
    public DbSet<CajaCuentaContable> CajasCuentaContable => Set<CajaCuentaContable>();
    public DbSet<BancoCuentaContable> BancosCuentaContable => Set<BancoCuentaContable>();
}
