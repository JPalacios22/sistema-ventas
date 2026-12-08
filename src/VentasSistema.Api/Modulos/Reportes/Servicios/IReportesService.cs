using VentasSistema.Api.Modulos.Reportes.Dtos;

namespace VentasSistema.Api.Modulos.Reportes.Servicios;

/// <summary>Contrato público del módulo Reportes: es lo único que usan los otros módulos.
/// Casos de uso: docs/casos-de-uso.md §3.8.</summary>
public interface IReportesService
{
    /// <summary>CU-REP-01 Seleccionar y filtrar reportes.</summary>
    Task<List<ReporteCatalogoDto>> ListarAsync();

    Task<ReporteCatalogoDto?> ObtenerAsync(long id);
}
