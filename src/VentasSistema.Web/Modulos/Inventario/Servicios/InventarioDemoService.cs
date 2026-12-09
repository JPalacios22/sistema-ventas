using VentasSistema.Web.Modulos.Inventario.Modelos;

namespace VentasSistema.Web.Modulos.Inventario.Servicios;

/// <summary>
/// Estado de demostración compartido por las páginas del módulo durante la sesión.
/// Más adelante, sus operaciones pueden sustituirse por llamadas a la API.
/// </summary>
public sealed class InventarioDemoService : IInventarioDemoService
{
    private readonly List<ProductoInventario> productos = [];
    private readonly List<AlmacenInventario> almacenes = [];
    private readonly List<MovimientoInventario> movimientos = [];
    private readonly List<ReposicionInventario> reposiciones = [];
    private readonly List<ReservaInventario> reservas = [];
    private readonly List<DevolucionInventario> devoluciones = [];
    private readonly List<AuditoriaInventario> auditoria = [];
    private readonly List<(int Venta, int Producto, int Cantidad)> vendidos = [];
    private int nextProduct = 7, nextWarehouse = 3, nextMovement = 6, nextRestock = 1, nextReservation = 1, nextReturn = 1;

    public IReadOnlyList<ProductoInventario> Productos => productos;
    public IReadOnlyList<AlmacenInventario> Almacenes => almacenes;
    public IReadOnlyList<MovimientoInventario> Movimientos => movimientos;
    public IReadOnlyList<ReposicionInventario> Reposiciones => reposiciones;
    public IReadOnlyList<ReservaInventario> Reservas => reservas;
    public IReadOnlyList<DevolucionInventario> Devoluciones => devoluciones;
    public IReadOnlyList<AuditoriaInventario> Auditoria => auditoria;
    public string[] Proveedores { get; } = ["Distribuidora Andina S.A.", "Tecnología del Pacífico"];
    public string[] Clientes { get; } = ["María Ortega", "Empresa Rosero Cía. Ltda."];
    public (int Id, string Nombre)[] Ventas { get; } = [(1, "VEN-000001")];
    public (int Id, int VentaId, string Nombre)[] Garantias { get; } = [(1, 1, "GAR-000001")];

    public InventarioDemoService()
    {
        productos.AddRange(new[]
        {
            new ProductoInventario { Id=1, CodigoSku="TEC-001", Nombre="Laptop Lenovo ThinkPad E14", PrecioUnitario=875, CostoUnitario=690 },
            new ProductoInventario { Id=2, CodigoSku="TEC-002", Nombre="Monitor Dell 24 pulgadas", PrecioUnitario=210, CostoUnitario=154 },
            new ProductoInventario { Id=3, CodigoSku="ACC-001", Nombre="Teclado inalámbrico Logitech", PrecioUnitario=42, CostoUnitario=28 },
            new ProductoInventario { Id=4, CodigoSku="ACC-002", Nombre="Mouse ergonómico", PrecioUnitario=24, CostoUnitario=14 },
            new ProductoInventario { Id=5, CodigoSku="CAB-001", Nombre="Cable HDMI 2 metros", PrecioUnitario=12, CostoUnitario=5 },
            new ProductoInventario { Id=6, CodigoSku="SER-001", Nombre="Instalación y configuración", Tipo="SERVICIO", PrecioUnitario=35, CostoUnitario=0 }
        });
        almacenes.AddRange([
            new AlmacenInventario { Id=1, Codigo="UIO-01", Nombre="Almacén principal", Direccion="Quito · Centro de distribución" },
            new AlmacenInventario { Id=2, Codigo="GYE-01", Nombre="Sucursal Guayaquil", Direccion="Guayaquil · Av. de las Américas" }
        ]);
        var opening = new[] { (1,1,36), (2,1,18), (3,1,8), (4,1,3), (5,2,62) };
        foreach (var (product, warehouse, count) in opening)
            AddMovement(product, warehouse, "ENTRADA", "INVENTARIO_INICIAL", count,
                productos[product - 1].CostoUnitario, "Saldo inicial de demostración");
        vendidos.Add((1, 1, 2));
    }

    public string NombreProducto(int id) => productos.FirstOrDefault(p => p.Id == id)?.Nombre ?? "Producto eliminado";
    public string NombreAlmacen(int id) => almacenes.FirstOrDefault(a => a.Id == id)?.Nombre ?? "Almacén eliminado";
    public bool ProductoDisponible(int id) => productos.Any(p => p.Id == id && p.Activo && p.Tipo == "BIEN");
    public bool AlmacenDisponible(int id) => almacenes.Any(a => a.Id == id && a.Activo);

    public IReadOnlyList<ExistenciaInventario> Existencias()
    {
        var keys = movimientos.Select(m => (m.ProductoId, m.AlmacenId))
            .Concat(reservas.Where(IsActive).SelectMany(r => r.Detalles.Select(d => (d.ProductoId, d.AlmacenId))))
            .Distinct();
        return keys.Select(k =>
        {
            var physical = movimientos.Where(m => m.ProductoId == k.ProductoId && m.AlmacenId == k.AlmacenId)
                .Sum(m => m.Tipo == "ENTRADA" ? m.Cantidad : -m.Cantidad);
            var held = reservas.Where(IsActive).SelectMany(r => r.Detalles)
                .Where(d => d.ProductoId == k.ProductoId && d.AlmacenId == k.AlmacenId).Sum(d => d.Cantidad);
            return new ExistenciaInventario(k.ProductoId, k.AlmacenId, physical, held, physical - held);
        }).OrderBy(s => NombreProducto(s.ProductoId)).ThenBy(s => NombreAlmacen(s.AlmacenId)).ToArray();
    }

    public int Disponible(int productId, int warehouseId) => Existencias()
        .FirstOrDefault(s => s.ProductoId == productId && s.AlmacenId == warehouseId)?.Disponible ?? 0;

    public void GuardarAlmacen(AlmacenInventario model)
    {
        Text(model.Codigo, 30, "El código es obligatorio y admite hasta 30 caracteres.");
        Text(model.Nombre, 100, "El nombre es obligatorio y admite hasta 100 caracteres.");
        OptionalText(model.Direccion, 250, "La dirección admite hasta 250 caracteres.");
        UniqueCode(almacenes.Where(a => a.Id != model.Id).Select(a => a.Codigo), model.Codigo, "El código de almacén ya existe.");
        if (model.Id == 0) { model.Id = nextWarehouse++; almacenes.Add(model); Log("Crear almacén", model.Codigo); }
        else { Replace(almacenes, model.Id, model, row => row.Id); Log("Editar almacén", model.Codigo); }
    }

    public void GuardarProducto(ProductoInventario model)
    {
        Text(model.CodigoSku, 50, "El SKU es obligatorio y admite hasta 50 caracteres.");
        Text(model.Nombre, 150, "El nombre es obligatorio y admite hasta 150 caracteres.");
        UniqueCode(productos.Where(p => p.Id != model.Id).Select(p => p.CodigoSku), model.CodigoSku, "El SKU ya existe.");
        if (model.Tipo is not ("BIEN" or "SERVICIO")) throw new InvalidOperationException("Seleccione un tipo válido.");
        Money(model.PrecioUnitario); Money(model.CostoUnitario); Money(model.TasaIva);
        if (model.TasaIva > 100) throw new InvalidOperationException("El IVA debe estar entre 0 y 100.");
        if (model.Id == 0) { model.Id = nextProduct++; productos.Add(model); Log("Crear producto", model.CodigoSku); }
        else { Replace(productos, model.Id, model, row => row.Id); Log("Editar producto", model.CodigoSku); }
    }

    public void RegistrarMovimiento(int productId, int warehouseId, string type, string reason, int quantity, decimal cost, string note)
    {
        Text(note, 255, "La observación es obligatoria y admite hasta 255 caracteres.");
        if (type is not ("ENTRADA" or "SALIDA")) throw new InvalidOperationException("Seleccione entrada o salida.");
        if (reason is not ("AJUSTE" or "INVENTARIO_INICIAL")) throw new InvalidOperationException("Use el flujo correspondiente para compras, ventas o devoluciones.");
        ValidateLine(productId, warehouseId, quantity, cost);
        if (type == "SALIDA" && Disponible(productId, warehouseId) < quantity) throw new InvalidOperationException("Stock disponible insuficiente.");
        AddMovement(productId, warehouseId, type, reason, quantity, cost, note);
        Log("Registrar movimiento", note);
    }

    public void CrearReposicion(int supplier, IReadOnlyList<DetalleInventario> details, string note)
    {
        ValidateDetails(details);
        if (supplier < 1 || supplier > Proveedores.Length) throw new InvalidOperationException("Seleccione un proveedor válido.");
        OptionalText(note, 255, "La observación admite hasta 255 caracteres.");
        reposiciones.Add(new ReposicionInventario { Id=nextRestock++, ProveedorId=supplier, Proveedor=Proveedores[supplier-1], Fecha=DateTime.Now, Observacion=note, Detalles=Copy(details) });
        Log("Crear reposición", note);
    }

    public void ProcesarReposicion(int id, string action)
    {
        var row = reposiciones.Single(r => r.Id == id);
        if (action == "aprobar" && row.Estado == "PENDIENTE") row.Estado = "APROBADA";
        else if (action == "rechazar" && row.Estado == "PENDIENTE") row.Estado = "RECHAZADA";
        else if (action == "recibir" && row.Estado == "APROBADA")
        {
            foreach (var d in row.Detalles) ValidateLine(d.ProductoId, d.AlmacenId, d.Cantidad, d.CostoUnitario);
            row.Estado = "RECIBIDA";
            foreach (var d in row.Detalles) AddMovement(d.ProductoId, d.AlmacenId, "ENTRADA", "COMPRA", d.Cantidad, d.CostoUnitario, $"Reposición #{row.Id}", restockId: row.Id);
        }
        else throw new InvalidOperationException("La reposición ya fue procesada o la transición no es válida.");
        Log($"{action} reposición", $"Reposición #{id}");
    }

    public void CrearReserva(int client, int? sale, DateTime? expiration, IReadOnlyList<DetalleInventario> details, string note)
    {
        ValidateDetails(details);
        if (client < 1 || client > Clientes.Length) throw new InvalidOperationException("Seleccione un cliente válido.");
        if (expiration.HasValue && expiration.Value <= DateTime.Now) throw new InvalidOperationException("La expiración debe ser futura.");
        if (sale.HasValue && (sale.Value != 1 || client != 1 || reservas.Any(r => r.VentaId == sale))) throw new InvalidOperationException("La venta debe pertenecer al cliente y no tener otra reserva.");
        foreach (var d in details) if (Disponible(d.ProductoId, d.AlmacenId) < d.Cantidad) throw new InvalidOperationException("Stock insuficiente para reservar.");
        OptionalText(note, 255, "La observación admite hasta 255 caracteres.");
        reservas.Add(new ReservaInventario { Id=nextReservation++, ClienteId=client, Cliente=Clientes[client-1], VentaId=sale, Expira=expiration, Fecha=DateTime.Now, Observacion=note, Detalles=Copy(details) });
        Log("Crear reserva", note);
    }

    public void ProcesarReserva(int id, string action)
    {
        var row = reservas.Single(r => r.Id == id);
        if (row.Estado != "ACTIVA") throw new InvalidOperationException("La reserva ya fue procesada.");
        var expired = row.Expira.HasValue && row.Expira <= DateTime.Now;
        if (action == "expirar" ? !expired : expired) throw new InvalidOperationException("La fecha no permite esta acción.");
        if (action is not ("consumir" or "cancelar" or "expirar")) throw new InvalidOperationException("Acción inválida.");
        // Cambiar primero el estado libera la reserva; consumo descuenta con una única salida.
        if (action == "consumir")
            foreach (var d in row.Detalles) if (Physical(d.ProductoId, d.AlmacenId) < d.Cantidad) throw new InvalidOperationException("El stock físico ya no alcanza para consumir esta reserva.");
        row.Estado = action == "consumir" ? "CONSUMIDA" : action == "cancelar" ? "CANCELADA" : "EXPIRADA";
        if (action == "consumir") foreach (var d in row.Detalles)
            AddMovement(d.ProductoId, d.AlmacenId, "SALIDA", "VENTA", d.Cantidad, Cost(d.ProductoId), $"Consumo de reserva #{id}", reservationId: id);
        Log($"{action} reserva", $"Reserva #{id}");
    }

    public void CrearDevolucion(int sale, int? warranty, string type, string reason, IReadOnlyList<DetalleInventario> details)
    {
        ValidateDetails(details);
        Text(reason, 255, "El motivo es obligatorio y admite hasta 255 caracteres.");
        if (sale != 1) throw new InvalidOperationException("Seleccione una venta válida.");
        if (warranty.HasValue && !Garantias.Any(g => g.Id == warranty && g.VentaId == sale)) throw new InvalidOperationException("La garantía no pertenece a la venta.");
        foreach (var d in details)
        {
            Text(d.Condicion, 30, "La condición es obligatoria y admite hasta 30 caracteres.");
            var sold = vendidos.Where(v => v.Venta == sale && v.Producto == d.ProductoId).Sum(v => v.Cantidad);
            var already = devoluciones.Where(r => r.VentaId == sale && r.Estado != "RECHAZADA").SelectMany(r => r.Detalles).Where(x => x.ProductoId == d.ProductoId).Sum(x => x.Cantidad);
            var requested = details.Where(x => x.ProductoId == d.ProductoId).Sum(x => x.Cantidad);
            if (already + requested > sold) throw new InvalidOperationException("La devolución supera las unidades vendidas o ya solicitadas.");
        }
        devoluciones.Add(new DevolucionInventario { Id=nextReturn++, VentaId=sale, GarantiaId=warranty, Tipo=type, Motivo=reason, Fecha=DateTime.Now, Detalles=Copy(details) });
        Log("Crear devolución", reason);
    }

    public void ProcesarDevolucion(int id, string action)
    {
        var row = devoluciones.Single(r => r.Id == id);
        if (row.Estado != "PENDIENTE" || action is not ("aprobar" or "rechazar")) throw new InvalidOperationException("La devolución ya fue procesada.");
        if (action == "aprobar") foreach (var d in row.Detalles.Where(d => d.ReintegrarStock)) ValidateLine(d.ProductoId, d.AlmacenId, d.Cantidad, Cost(d.ProductoId));
        row.Estado = action == "aprobar" ? "APROBADA" : "RECHAZADA";
        if (action == "aprobar") foreach (var d in row.Detalles.Where(d => d.ReintegrarStock))
            AddMovement(d.ProductoId, d.AlmacenId, "ENTRADA", "DEVOLUCION", d.Cantidad, Cost(d.ProductoId), $"Devolución #{id}: {row.Motivo}", returnId: id);
        Log($"{action} devolución", $"Devolución #{id}");
    }

    public IReadOnlyList<LineaReporteInventario> Reporte(DateOnly? from, DateOnly? to, int? productId, int? warehouseId)
    {
        var balances = new Dictionary<(int Product, int Warehouse), int>();
        var result = new List<LineaReporteInventario>();
        foreach (var m in movimientos.OrderBy(m => m.Fecha).ThenBy(m => m.Id))
        {
            var key = (m.ProductoId, m.AlmacenId);
            var previous = balances.GetValueOrDefault(key);
            var next = previous + (m.Tipo == "ENTRADA" ? m.Cantidad : -m.Cantidad);
            balances[key] = next;
            if ((!from.HasValue || DateOnly.FromDateTime(m.Fecha) >= from) && (!to.HasValue || DateOnly.FromDateTime(m.Fecha) <= to)
                && (!productId.HasValue || m.ProductoId == productId) && (!warehouseId.HasValue || m.AlmacenId == warehouseId))
                result.Add(new LineaReporteInventario(m, previous, next, (m.Tipo == "ENTRADA" ? 1 : -1) * m.Cantidad * m.CostoUnitario));
        }
        return result;
    }

    public void RegistrarConsulta(string accion, string motivo) => Log(accion, motivo);

    public string Trazabilidad(string kind, int id)
    {
        if (kind == "reposicion")
        {
            var row = reposiciones.FirstOrDefault(r => r.Id == id);
            return row is null ? "No existe la reposición." : $"Reposición #{id} · {row.Proveedor} · {row.Estado}. Movimientos relacionados: {string.Join(", ", movimientos.Where(m => m.ReposicionId == id).Select(m => $"#{m.Id} {m.Tipo} {m.Cantidad}"))}";
        }
        if (kind == "reserva")
        {
            var row = reservas.FirstOrDefault(r => r.Id == id);
            return row is null ? "No existe la reserva." : $"Reserva #{id} · {row.Cliente} · {row.Estado}" + (row.VentaId.HasValue ? $" · {VentaReferencia(row.VentaId.Value)}" : "") + $". Movimientos: {string.Join(", ", movimientos.Where(m => m.ReservaId == id).Select(m => $"#{m.Id} {m.Tipo} {m.Cantidad}"))}";
        }
        if (kind == "devolucion")
        {
            var row = devoluciones.FirstOrDefault(r => r.Id == id);
            if (row is null) return "No existe la devolución.";
            var warranty = Garantias.FirstOrDefault(g => g.Id == row.GarantiaId);
            var warrantyText = row.GarantiaId.HasValue ? $" · Garantía {(warranty.Id == 0 ? $"#{row.GarantiaId}" : warranty.Nombre)}" : "";
            return $"Devolución #{id} · {VentaReferencia(row.VentaId)}{warrantyText} · {row.Estado}. Movimientos: {string.Join(", ", movimientos.Where(m => m.DevolucionId == id).Select(m => $"#{m.Id} {m.Tipo} {m.Cantidad}"))}";
        }
        return $"Movimiento #{id}: {movimientos.FirstOrDefault(m => m.Id == id)?.Observacion ?? "No existe el movimiento."}";
    }

    private string VentaReferencia(int id)
    {
        var sale = Ventas.FirstOrDefault(v => v.Id == id);
        var warranties = string.Join(", ", Garantias.Where(g => g.VentaId == id).Select(g => g.Nombre));
        return $"Venta {(sale.Id == 0 ? $"#{id}" : sale.Nombre)}" + (id == 1 ? " · Factura 001-001-000000001" : "") + (string.IsNullOrEmpty(warranties) ? "" : $" · Garantías: {warranties}");
    }

    private bool IsActive(ReservaInventario r) => r.Estado == "ACTIVA" && (!r.Expira.HasValue || r.Expira > DateTime.Now);
    private int Physical(int p, int w) => movimientos.Where(m => m.ProductoId == p && m.AlmacenId == w).Sum(m => m.Tipo == "ENTRADA" ? m.Cantidad : -m.Cantidad);
    private decimal Cost(int id) => productos.First(p => p.Id == id).CostoUnitario;
    private void AddMovement(int p, int w, string type, string reason, int qty, decimal cost, string note, int? restockId = null, int? reservationId = null, int? returnId = null)
        => movimientos.Add(new MovimientoInventario { Id=nextMovement++, ProductoId=p, AlmacenId=w, Tipo=type, Motivo=reason, Cantidad=qty, CostoUnitario=cost, Observacion=note, Fecha=DateTime.Now, ReposicionId=restockId, ReservaId=reservationId, DevolucionId=returnId });
    private void ValidateDetails(IReadOnlyList<DetalleInventario> details)
    {
        if (details.Count == 0) throw new InvalidOperationException("Agregue al menos un detalle.");
        if (details.Select(d => (d.ProductoId, d.AlmacenId)).Distinct().Count() != details.Count) throw new InvalidOperationException("No repita producto y almacén en el mismo documento.");
        foreach (var d in details) ValidateLine(d.ProductoId, d.AlmacenId, d.Cantidad, d.CostoUnitario);
    }
    private void ValidateLine(int p, int w, int qty, decimal cost)
    {
        if (qty <= 0) throw new InvalidOperationException("La cantidad debe ser un entero positivo.");
        if (!ProductoDisponible(p)) throw new InvalidOperationException("Seleccione un bien activo.");
        if (!AlmacenDisponible(w)) throw new InvalidOperationException("Seleccione un almacén activo.");
        Money(cost);
    }
    private static List<DetalleInventario> Copy(IEnumerable<DetalleInventario> rows) => rows.Select(d => new DetalleInventario { ProductoId=d.ProductoId, AlmacenId=d.AlmacenId, Cantidad=d.Cantidad, CostoUnitario=d.CostoUnitario, Condicion=d.Condicion, ReintegrarStock=d.ReintegrarStock }).ToList();
    private static void Text(string? value, int max, string message) { if (string.IsNullOrWhiteSpace(value) || value.Length > max) throw new InvalidOperationException(message); }
    private static void OptionalText(string? value, int max, string message) { if (value?.Length > max) throw new InvalidOperationException(message); }
    private static void Money(decimal value) { if (value < 0 || decimal.Round(value, 2) != value) throw new InvalidOperationException("El importe debe ser no negativo y tener hasta dos decimales."); }
    private static void UniqueCode(IEnumerable<string> codes, string value, string message) { if (codes.Any(c => string.Equals(c.Trim(), value.Trim(), StringComparison.CurrentCultureIgnoreCase))) throw new InvalidOperationException(message); }
    private static void Replace<T>(List<T> rows, int id, T model, Func<T, int> getId)
    {
        var index = rows.FindIndex(r => getId(r) == id);
        if (index < 0) throw new InvalidOperationException("No se encontró el registro.");
        rows[index] = model;
    }
    private void Log(string action, string note) => auditoria.Add(new AuditoriaInventario(DateTime.Now, action, note));
}
