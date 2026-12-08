using Microsoft.AspNetCore.Mvc;
using VentasSistema.Api.Modulos.Facturacion.Dtos;
using VentasSistema.Api.Modulos.Facturacion.Servicios;

namespace VentasSistema.Api.Modulos.Facturacion.Controladores;

[ApiController]
[Route("api/facturas")]
public class FacturasController(IFacturacionService servicio) : ControllerBase
{
    /// <summary>Facturas emitidas (base de CU-FAC-05 y CU-FAC-06).</summary>
    [HttpGet]
    public Task<List<FacturaDto>> Listar() => servicio.ListarAsync();

    [HttpGet("{id:long}")]
    public async Task<ActionResult<FacturaDto>> Obtener(long id) =>
        await servicio.ObtenerAsync(id) is { } dto ? dto : NotFound();
}
