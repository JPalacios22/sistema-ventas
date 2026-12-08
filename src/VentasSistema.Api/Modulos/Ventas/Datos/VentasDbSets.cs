// Generado: tablas del módulo Ventas. Agrega aquí los DbSet de tu módulo; no toques los de otros.
namespace VentasSistema.Api.Compartido;

public partial class SistemaVentasDbContext
{
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
}
