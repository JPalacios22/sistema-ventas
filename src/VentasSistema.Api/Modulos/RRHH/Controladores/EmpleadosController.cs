using Microsoft.AspNetCore.Mvc;
using VentasSistema.Api.Modulos.RRHH.Dtos;
using VentasSistema.Api.Modulos.RRHH.Servicios;

namespace VentasSistema.Api.Modulos.RRHH.Controladores;

[ApiController]
[Route("api/empleados")]
public class EmpleadosController(IRrhhService servicio) : ControllerBase
{
    /// <summary>CU-RRH-01 Gestionar empleados.</summary>
    [HttpGet]
    public Task<List<EmpleadoDto>> Listar() => servicio.ListarAsync();

    [HttpGet("{id:long}")]
    public async Task<ActionResult<EmpleadoDto>> Obtener(long id) =>
        await servicio.ObtenerAsync(id) is { } dto ? dto : NotFound();
}
