using System.Linq.Expressions;
using VentasSistema.Api.Modulos.Ventas.Dtos;

namespace VentasSistema.Api.Modulos.Ventas.Servicios;

public class VentasService(SistemaVentasDbContext db) : IVentasService
{
    private static readonly Expression<Func<Venta, VentaDto>> ADto = x => new VentaDto(
        x.IdVenta, x.Fecha, x.Estado, x.IdCliente, x.Cliente.Persona.NombresRazonSocial, x.IdTurno);

    public Task<List<VentaDto>> ListarAsync(long? idCliente, long? idTurno) =>
        db.Ventas
            .Where(x => idCliente == null || x.IdCliente == idCliente)
            .Where(x => idTurno == null || x.IdTurno == idTurno)
            .OrderByDescending(x => x.Fecha)
            .Select(ADto)
            .ToListAsync();

    public Task<VentaDto?> ObtenerAsync(long id) =>
        db.Ventas.Where(x => x.IdVenta == id).Select(ADto).FirstOrDefaultAsync();
}
