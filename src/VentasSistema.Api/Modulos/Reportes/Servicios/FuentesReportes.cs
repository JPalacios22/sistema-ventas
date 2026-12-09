using VentasSistema.Api.Modulos.Reportes.Dtos;

namespace VentasSistema.Api.Modulos.Reportes.Servicios;

public class FuentesReportes(SistemaVentasDbContext db)
{
    public const int MaxFilas = 5000;
    public static string Tipo(string codigo) => codigo.Split('-').ElementAtOrDefault(1) ?? "";
    public static string Unidad(string tipo) => tipo switch
    {
        "CLI" => "Límite de crédito", "RRH" => "Salario mensual", "INV" => "Movimiento valorado (entradas + / salidas -)",
        "VTA" or "FAC" => "Importe con descuento e IVA", "TES" => "Monto de movimientos", _ => "Monto de operaciones"
    };

    public async Task<List<FilaReporteDto>> Leer(string tipo, ConsultaReporteDto f, bool enmascarar)
    {
        var inicio = f.FechaInicio.ToDateTime(TimeOnly.MinValue);
        var fin = f.FechaFin.AddDays(1).ToDateTime(TimeOnly.MinValue);
        IQueryable<FilaReporteDto> q = tipo switch
        {
            "VTA" => db.Ventas.AsNoTracking().Where(x => x.Fecha >= inicio && x.Fecha < fin)
                .Select(x => new FilaReporteDto { Id = x.IdVenta, Fecha = x.Fecha, Referencia = "VTA-" + x.IdVenta, Descripcion = enmascarar ? "Cliente protegido" : x.Cliente.Persona.NombresRazonSocial, Estado = x.Estado, Cantidad = x.Detalles.Sum(d => d.Cantidad), Valor = x.Detalles.Sum(d => Math.Round(d.Cantidad * d.PrecioUnitario * (1 - d.PorcentajeDescuento / 100) * (1 + d.TasaIva / 100), 2)), IdCliente = x.IdCliente, IdTurno = x.IdTurno, IdProducto = null, IdAlmacen = null, IdKardex = null, IdCaja = null }),
            "FAC" => db.Facturas.AsNoTracking().Where(x => x.FechaEmision >= inicio && x.FechaEmision < fin)
                .Select(x => new FilaReporteDto { Id = x.IdFactura, Fecha = x.FechaEmision, Referencia = x.NumeroComprobante, Descripcion = enmascarar ? "Cliente protegido" : x.Venta.Cliente.Persona.NombresRazonSocial, Estado = x.EstadoFactura, Cantidad = x.Venta.Detalles.Sum(d => d.Cantidad), Valor = x.Venta.Detalles.Sum(d => Math.Round(d.Cantidad * d.PrecioUnitario * (1 - d.PorcentajeDescuento / 100) * (1 + d.TasaIva / 100), 2)), IdCliente = x.Venta.IdCliente, IdTurno = x.Venta.IdTurno, IdProducto = null, IdAlmacen = null, IdKardex = null, IdCaja = null }),
            "INV" => db.MovimientosInventario.AsNoTracking().Where(x => x.FechaMovimiento >= inicio && x.FechaMovimiento < fin)
                .Select(x => new FilaReporteDto { Id = x.IdMovimientoInventario, Fecha = x.FechaMovimiento, Referencia = "KDX-" + x.IdKardex, Descripcion = x.Kardex.Producto.Nombre + " / " + x.MotivoMovimiento, Estado = x.TipoMovimiento, Cantidad = x.TipoMovimiento == "SALIDA" ? -x.Cantidad : x.Cantidad, Valor = (x.TipoMovimiento == "SALIDA" ? -x.Cantidad : x.Cantidad) * x.CostoUnitario, IdCliente = null, IdTurno = null, IdProducto = x.Kardex.IdProducto, IdAlmacen = x.Kardex.IdAlmacen, IdKardex = x.IdKardex, IdCaja = null }),
            "CON" => db.OperacionesContables.AsNoTracking().Where(x => x.Fecha >= f.FechaInicio && x.Fecha <= f.FechaFin)
                .Select(x => new FilaReporteDto { Id = x.IdOperacionContable, Fecha = x.Fecha.ToDateTime(TimeOnly.MinValue), Referencia = "CON-" + x.IdOperacionContable, Descripcion = x.TipoOperacion + " / " + (x.Descripcion ?? ""), Estado = x.Estado, Cantidad = 1, Valor = x.Monto, IdCliente = null, IdTurno = null, IdProducto = null, IdAlmacen = null, IdKardex = x.IdKardex, IdCaja = null }),
            "TES" => db.MovimientosDinero.AsNoTracking().Where(x => x.FechaHora >= inicio && x.FechaHora < fin)
                .Select(x => new FilaReporteDto { Id = x.IdMovimientoDinero, Fecha = x.FechaHora, Referencia = "TES-" + x.IdMovimientoDinero, Descripcion = x.IdCaja != null ? "Caja " + x.IdCaja : "Cuenta bancaria " + x.IdCuentaBancaria, Estado = x.TipoOperacion, Cantidad = 1, Valor = x.Monto, IdCliente = null, IdTurno = null, IdProducto = null, IdAlmacen = null, IdKardex = null, IdCaja = x.IdCaja }),
            "CLI" => db.Clientes.AsNoTracking().Where(x => x.Persona.FechaRegistro >= inicio && x.Persona.FechaRegistro < fin)
                .Select(x => new FilaReporteDto { Id = x.IdCliente, Fecha = x.Persona.FechaRegistro, Referencia = "CLI-" + x.IdCliente, Descripcion = enmascarar ? "Cliente protegido" : x.Persona.NombresRazonSocial + " " + (x.Persona.Apellidos ?? ""), Estado = x.Persona.Activo ? "ACTIVO" : "INACTIVO", Cantidad = 1, Valor = x.LimiteCredito, IdCliente = x.IdCliente, IdTurno = null, IdProducto = null, IdAlmacen = null, IdKardex = null, IdCaja = null }),
            "RRH" => db.Empleados.AsNoTracking().Where(x => x.FechaIngreso >= f.FechaInicio && x.FechaIngreso <= f.FechaFin)
                .Select(x => new FilaReporteDto { Id = x.IdEmpleado, Fecha = x.FechaIngreso.ToDateTime(TimeOnly.MinValue), Referencia = x.CodigoEmpleado, Descripcion = enmascarar ? "Empleado protegido" : x.Persona.NombresRazonSocial + " " + (x.Persona.Apellidos ?? ""), Estado = x.Estado, Cantidad = 1, Valor = enmascarar ? 0 : x.Salario, IdCliente = null, IdTurno = null, IdProducto = null, IdAlmacen = null, IdKardex = null, IdCaja = null }),
            _ => throw new ArgumentException("El código del catálogo no tiene una fuente implementada.")
        };
        if (f.IdCliente is not null) q = q.Where(x => x.IdCliente == f.IdCliente);
        if (f.IdTurno is not null) q = q.Where(x => x.IdTurno == f.IdTurno);
        if (f.IdProducto is not null) q = q.Where(x => x.IdProducto == f.IdProducto);
        if (f.IdAlmacen is not null) q = q.Where(x => x.IdAlmacen == f.IdAlmacen);
        if (!string.IsNullOrWhiteSpace(f.Estado)) q = q.Where(x => x.Estado == f.Estado);
        if (!string.IsNullOrWhiteSpace(f.Busqueda)) q = q.Where(x => x.Referencia.Contains(f.Busqueda) || x.Descripcion.Contains(f.Busqueda));
        var filas = await q.OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Id).Take(MaxFilas + 1).ToListAsync();
        if (filas.Count > MaxFilas) throw new ArgumentException("La consulta supera 5000 registros. Reduce el período o aplica más filtros.");
        return filas;
    }
}
