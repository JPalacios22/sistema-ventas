// Generado: tablas del módulo Inventario. Agrega aquí los DbSet de tu módulo; no toques los de otros.
namespace VentasSistema.Api.Compartido;

public partial class SistemaVentasDbContext
{
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Almacen> Almacenes => Set<Almacen>();
    public DbSet<Kardex> Kardex => Set<Kardex>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<DetalleReserva> DetallesReserva => Set<DetalleReserva>();
    public DbSet<Devolucion> Devoluciones => Set<Devolucion>();
    public DbSet<DetalleDevolucion> DetallesDevolucion => Set<DetalleDevolucion>();
    public DbSet<Reposicion> Reposiciones => Set<Reposicion>();
    public DbSet<DetalleReposicion> DetallesReposicion => Set<DetalleReposicion>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<CuentaProveedor> CuentasProveedor => Set<CuentaProveedor>();
}
