// Generado: tablas del módulo Facturacion. Agrega aquí los DbSet de tu módulo; no toques los de otros.
namespace VentasSistema.Api.Compartido;

public partial class SistemaVentasDbContext
{
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<FacturaEmisor> FacturasEmisor => Set<FacturaEmisor>();
    public DbSet<FacturaReceptor> FacturasReceptor => Set<FacturaReceptor>();
    public DbSet<Garantia> Garantias => Set<Garantia>();
    public DbSet<CuentaPorCobrar> CuentasPorCobrar => Set<CuentaPorCobrar>();
    public DbSet<Negocio> Negocios => Set<Negocio>();
}
