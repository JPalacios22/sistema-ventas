using System.Linq.Expressions;
using VentasSistema.Api.Modulos.Tesoreria.Dtos;

namespace VentasSistema.Api.Modulos.Tesoreria.Servicios;

public class TesoreriaService(SistemaVentasDbContext db) : ITesoreriaService
{
    private static readonly Expression<Func<Caja, CajaDto>> ADto = x => new CajaDto(
        x.IdCaja, x.NombreCaja, x.Estado, x.SaldoInicial);

    public Task<List<CajaDto>> ListarAsync() =>
        db.Cajas
            .OrderBy(x => x.NombreCaja)
            .Select(ADto)
            .ToListAsync();

    public Task<CajaDto?> ObtenerAsync(long id) =>
        db.Cajas.Where(x => x.IdCaja == id).Select(ADto).FirstOrDefaultAsync();

    public Task<Turno?> ObtenerTurnoAbiertoAsync(long idEmpleado) =>
        throw new NotImplementedException("CU-TES-02: pendiente del grupo de Tesoreria.");

    public Task<long> RegistrarCobroAsync(long idFactura, long idFormaPago, decimal monto, long? idCaja, long? idCuentaBancaria, string? referenciaBancaria) =>
        throw new NotImplementedException("CU-TES-04: pendiente del grupo de Tesoreria.");

    public Task<long> DevolverDineroAsync(long idDevolucion, decimal monto, long? idCaja, long? idCuentaBancaria) =>
        throw new NotImplementedException("CU-TES-05: pendiente del grupo de Tesoreria.");

    public Task<long> RegistrarPagoAsync(decimal monto, long? idCaja, long? idCuentaBancaria) =>
        throw new NotImplementedException("CU-TES-06: pendiente del grupo de Tesoreria.");

    public Task AbrirCarteraAsync(long idCuentaPorCobrar) =>
        throw new NotImplementedException("CU-TES-07: pendiente del grupo de Tesoreria.");
}
