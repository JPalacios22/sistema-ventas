using System.Linq.Expressions;
using VentasSistema.Api.Modulos.Reportes.Dtos;

namespace VentasSistema.Api.Modulos.Reportes.Servicios;

public class ReportesService(SistemaVentasDbContext db) : IReportesService
{
    private static readonly Expression<Func<ReportesCatalogo, ReporteCatalogoDto>> ADto = x => new ReporteCatalogoDto(
        x.IdReportesCatalogo, x.CodigoReporte, x.NombreReporte, x.Modulo.Nombre, x.Activo);

    public Task<List<ReporteCatalogoDto>> ListarAsync() =>
        db.ReportesCatalogo
            .OrderBy(x => x.CodigoReporte)
            .Select(ADto)
            .ToListAsync();

    public Task<ReporteCatalogoDto?> ObtenerAsync(long id) =>
        db.ReportesCatalogo.Where(x => x.IdReportesCatalogo == id).Select(ADto).FirstOrDefaultAsync();
}
