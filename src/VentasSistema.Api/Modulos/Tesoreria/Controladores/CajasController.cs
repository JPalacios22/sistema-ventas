using Microsoft.AspNetCore.Mvc;
using VentasSistema.Api.Modulos.Tesoreria.Dtos;
using VentasSistema.Api.Modulos.Tesoreria.Servicios;

namespace VentasSistema.Api.Modulos.Tesoreria.Controladores;

[ApiController]
[Route("api/cajas")]
public class CajasController(ITesoreriaService servicio) : ControllerBase
{
    /// <summary>CU-TES-01 Configurar cajas.</summary>
    [HttpGet]
    public Task<List<CajaDto>> Listar() => servicio.ListarAsync();

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CajaDto>> Obtener(long id) =>
        await servicio.ObtenerAsync(id) is { } dto ? dto : NotFound();
}
