using System.Linq.Expressions;
using VentasSistema.Api.Modulos.Contabilidad.Dtos;

namespace VentasSistema.Api.Modulos.Contabilidad.Servicios;

public class ContabilidadService(SistemaVentasDbContext db) : IContabilidadService
{
    private static readonly Expression<Func<CuentaContable, CuentaContableDto>> ADto = x => new CuentaContableDto(
        x.IdCuentaContable, x.Codigo, x.Nombre, x.Tipo, x.Naturaleza, x.Estado);

    public Task<List<CuentaContableDto>> ListarAsync() =>
        db.CuentasContables
            .OrderBy(x => x.Codigo)
            .Select(ADto)
            .ToListAsync();

    public Task<CuentaContableDto?> ObtenerAsync(long id) =>
        db.CuentasContables.Where(x => x.IdCuentaContable == id).Select(ADto).FirstOrDefaultAsync();

    public Task<bool> PeriodoAbiertoAsync(DateOnly fecha) =>
        throw new NotImplementedException("CU-CON-04: pendiente del grupo de Contabilidad.");

    public Task RegistrarVentaAsync(long idFactura) =>
        throw new NotImplementedException("CU-CON-06: pendiente del grupo de Contabilidad.");

    public Task RevertirVentaAsync(long idFactura) =>
        throw new NotImplementedException("CU-CON-09: pendiente del grupo de Contabilidad.");

    public Task RegistrarMovimientoDineroAsync(long idMovimientoDinero) =>
        throw new NotImplementedException("CU-CON-06: pendiente del grupo de Contabilidad.");

    public Task RegistrarNominaAsync(long idNominaEmpleado) =>
        throw new NotImplementedException("CU-CON-06: pendiente del grupo de Contabilidad.");

    public Task RegistrarCompraAsync(long idReposicion) =>
        throw new NotImplementedException("CU-CON-06: pendiente del grupo de Contabilidad.");
}
