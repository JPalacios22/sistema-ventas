using VentasSistema.Web.Modulos.Inventario.Modelos;

namespace VentasSistema.Web.Modulos.Inventario.Servicios;

/// <summary>Contrato de operaciones usado por las páginas del inventario.</summary>
public interface IInventarioDemoService
{
    IReadOnlyList<ProductoInventario> Productos { get; }
    IReadOnlyList<AlmacenInventario> Almacenes { get; }
    IReadOnlyList<MovimientoInventario> Movimientos { get; }
    IReadOnlyList<ReposicionInventario> Reposiciones { get; }
    IReadOnlyList<ReservaInventario> Reservas { get; }
    IReadOnlyList<DevolucionInventario> Devoluciones { get; }
    IReadOnlyList<AuditoriaInventario> Auditoria { get; }
    string[] Proveedores { get; }
    string[] Clientes { get; }
    (int Id, string Nombre)[] Ventas { get; }
    (int Id, int VentaId, string Nombre)[] Garantias { get; }
    string NombreProducto(int id);
    string NombreAlmacen(int id);
    bool ProductoDisponible(int id);
    bool AlmacenDisponible(int id);
    IReadOnlyList<ExistenciaInventario> Existencias();
    int Disponible(int productId, int warehouseId);
    void GuardarAlmacen(AlmacenInventario model);
    void GuardarProducto(ProductoInventario model);
    void RegistrarMovimiento(int productId, int warehouseId, string type, string reason, int quantity, decimal cost, string note);
    void CrearReposicion(int supplier, IReadOnlyList<DetalleInventario> details, string note);
    void ProcesarReposicion(int id, string action);
    void CrearReserva(int client, int? sale, DateTime? expiration, IReadOnlyList<DetalleInventario> details, string note);
    void ProcesarReserva(int id, string action);
    void CrearDevolucion(int sale, int? warranty, string type, string reason, IReadOnlyList<DetalleInventario> details);
    void ProcesarDevolucion(int id, string action);
    IReadOnlyList<LineaReporteInventario> Reporte(DateOnly? from, DateOnly? to, int? productId, int? warehouseId);
    void RegistrarConsulta(string accion, string motivo);
    string Trazabilidad(string kind, int id);
}
