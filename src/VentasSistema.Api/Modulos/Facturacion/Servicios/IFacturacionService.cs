using VentasSistema.Api.Modulos.Facturacion.Dtos;

namespace VentasSistema.Api.Modulos.Facturacion.Servicios;

/// <summary>Contrato público del módulo Facturacion: es lo único que usan los otros módulos.
/// Casos de uso: docs/casos-de-uso.md §3.3.</summary>
public interface IFacturacionService
{
    /// <summary>Facturas emitidas (base de CU-FAC-05 y CU-FAC-06).</summary>
    Task<List<FacturaDto>> ListarAsync();

    Task<FacturaDto?> ObtenerAsync(long id);

    /// <summary>CU-FAC-01. Ventas al confirmar: factura, emisor, receptor y cuenta por cobrar. Devuelve id_factura.</summary>
    Task<long> EmitirAsync(long idVenta, long idEncargado);

    /// <summary>CU-FAC-03. Ventas al anular.</summary>
    Task AnularAsync(long idFactura);
}
