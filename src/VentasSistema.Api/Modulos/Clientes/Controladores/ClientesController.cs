using Microsoft.AspNetCore.Mvc;
using VentasSistema.Api.Modulos.Clientes.Dtos;
using VentasSistema.Api.Modulos.Clientes.Servicios;

namespace VentasSistema.Api.Modulos.Clientes.Controladores;

[ApiController]
[Route("api/clientes")]
public class ClientesController(IClientesService servicio) : ControllerBase
{
    /// <summary>CU-CLI-06 Buscar clientes.</summary>
    [HttpGet]
    public Task<List<ClienteDto>> Listar() => servicio.ListarAsync();

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ClienteDto>> Obtener(long id) =>
        await servicio.ObtenerAsync(id) is { } dto ? dto : NotFound();
}
