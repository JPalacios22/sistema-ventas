using System.Linq.Expressions;
using VentasSistema.Api.Modulos.Inventario.Dtos;

namespace VentasSistema.Api.Modulos.Inventario.Servicios;

public class InventarioService(SistemaVentasDbContext db) : IInventarioService
{
    private static readonly Expression<Func<Producto, ProductoDto>> ADto = x => new ProductoDto(
        x.IdProducto, x.CodigoSku, x.Nombre, x.Tipo, x.PrecioUnitario, x.TasaIva, x.EstaActivo);

    public Task<List<ProductoDto>> ListarAsync() =>
        db.Productos
            .OrderBy(x => x.Nombre)
            .Select(ADto)
            .ToListAsync();

    public Task<ProductoDto?> ObtenerAsync(long id) =>
        db.Productos.Where(x => x.IdProducto == id).Select(ADto).FirstOrDefaultAsync();

    public Task<int> ConsultarExistenciaAsync(long idProducto, long idAlmacen) =>
        throw new NotImplementedException("CU-INV-06: pendiente del grupo de Inventario.");

    public Task<long> ReservarAsync(long idVenta, DateTime expiracion) =>
        throw new NotImplementedException("CU-INV-07: pendiente del grupo de Inventario.");

    public Task CancelarReservaAsync(long idReserva) =>
        throw new NotImplementedException("CU-INV-07: pendiente del grupo de Inventario.");

    public Task RegistrarSalidaVentaAsync(long idVenta) =>
        throw new NotImplementedException("CU-INV-08: pendiente del grupo de Inventario.");

    public Task<long> DevolucionPorAnulacionAsync(long idVenta, string motivo) =>
        throw new NotImplementedException("CU-INV-09: pendiente del grupo de Inventario.");
}
