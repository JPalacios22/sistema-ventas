using System.Linq.Expressions;
using VentasSistema.Api.Modulos.Facturacion.Dtos;

namespace VentasSistema.Api.Modulos.Facturacion.Servicios;

public class FacturacionService(SistemaVentasDbContext db) : IFacturacionService
{
    private static readonly Expression<Func<Factura, FacturaDto>> ADto = x => new FacturaDto(
        x.IdFactura, x.NumeroComprobante, x.FechaEmision, x.EstadoFactura, x.IdVenta);

    public Task<List<FacturaDto>> ListarAsync() =>
        db.Facturas
            .OrderByDescending(x => x.FechaEmision)
            .Select(ADto)
            .ToListAsync();

    public Task<FacturaDto?> ObtenerAsync(long id) =>
        db.Facturas.Where(x => x.IdFactura == id).Select(ADto).FirstOrDefaultAsync();

    public Task<long> EmitirAsync(long idVenta, long idEncargado) =>
        throw new NotImplementedException("CU-FAC-01: pendiente del grupo de Facturacion.");

    public Task AnularAsync(long idFactura) =>
        throw new NotImplementedException("CU-FAC-03: pendiente del grupo de Facturacion.");
}
