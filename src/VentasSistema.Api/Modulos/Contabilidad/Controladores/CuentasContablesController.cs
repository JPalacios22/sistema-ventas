using Microsoft.AspNetCore.Mvc;
using VentasSistema.Api.Modulos.Contabilidad.Dtos;
using VentasSistema.Api.Modulos.Contabilidad.Servicios;

namespace VentasSistema.Api.Modulos.Contabilidad.Controladores;

[ApiController]
[Route("api/cuentas-contables")]
public class CuentasContablesController(IContabilidadService servicio) : ControllerBase
{
    /// <summary>CU-CON-02 Gestionar plan de cuentas.</summary>
    [HttpGet]
    public Task<List<CuentaContableDto>> Listar() => servicio.ListarAsync();

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CuentaContableDto>> Obtener(long id) =>
        await servicio.ObtenerAsync(id) is { } dto ? dto : NotFound();
}
