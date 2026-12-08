using Microsoft.AspNetCore.Mvc;
using VentasSistema.Api.Modulos.Ventas.Dtos;
using VentasSistema.Api.Modulos.Ventas.Servicios;

namespace VentasSistema.Api.Modulos.Ventas.Controladores;

[ApiController]
[Route("api/ventas")]
public class VentasController(IVentasService servicio) : ControllerBase
{
    /// <summary>CU-VEN-08 Buscar ventas por cliente y CU-VEN-10 Obtener ventas por turno.</summary>
    [HttpGet]
    public Task<List<VentaDto>> Listar([FromQuery] long? idCliente, [FromQuery] long? idTurno) => servicio.ListarAsync(idCliente, idTurno);

    [HttpGet("{id:long}")]
    public async Task<ActionResult<VentaDto>> Obtener(long id) =>
        await servicio.ObtenerAsync(id) is { } dto ? dto : NotFound();
}
