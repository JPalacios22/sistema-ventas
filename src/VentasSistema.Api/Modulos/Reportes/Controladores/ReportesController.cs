using Microsoft.AspNetCore.Mvc;
using VentasSistema.Api.Modulos.Reportes.Dtos;
using VentasSistema.Api.Modulos.Reportes.Servicios;

namespace VentasSistema.Api.Modulos.Reportes.Controladores;

[ApiController]
[Route("api/reportes")]
public class ReportesController(IReportesService servicio) : ControllerBase
{
    /// <summary>CU-REP-01 Seleccionar y filtrar reportes.</summary>
    [HttpGet]
    public Task<List<ReporteCatalogoDto>> Listar() => servicio.ListarAsync();

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ReporteCatalogoDto>> Obtener(long id) =>
        await servicio.ObtenerAsync(id) is { } dto ? dto : NotFound();
}
