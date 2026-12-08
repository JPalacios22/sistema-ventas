using VentasSistema.Api.Modulos.Inventario.Dtos;

namespace VentasSistema.Api.Modulos.Inventario.Servicios;

/// <summary>Contrato público del módulo Inventario: es lo único que usan los otros módulos.
/// Casos de uso: docs/casos-de-uso.md §3.1.</summary>
public interface IInventarioService
{
    /// <summary>CU-INV-01 a 04 Catálogo de productos.</summary>
    Task<List<ProductoDto>> ListarAsync();

    Task<ProductoDto?> ObtenerAsync(long id);

    /// <summary>CU-INV-06. Ventas y Facturación: stock disponible.</summary>
    Task<int> ConsultarExistenciaAsync(long idProducto, long idAlmacen);

    /// <summary>CU-INV-07. Ventas: reserva stock temporal para una venta. Devuelve id_reserva.</summary>
    Task<long> ReservarAsync(long idVenta, DateTime expiracion);

    /// <summary>CU-INV-07. Ventas: libera una reserva.</summary>
    Task CancelarReservaAsync(long idReserva);

    /// <summary>CU-INV-08. Ventas al confirmar: salida de stock de la venta.</summary>
    Task RegistrarSalidaVentaAsync(long idVenta);

    /// <summary>CU-INV-09. Ventas al anular una venta confirmada: devolución automática. Devuelve id_devolucion.</summary>
    Task<long> DevolucionPorAnulacionAsync(long idVenta, string motivo);
}
