using Microsoft.AspNetCore.Mvc;
using VentasSistema.Api.Modulos.Inventario.Dtos;
using VentasSistema.Api.Modulos.Inventario.Servicios;

namespace VentasSistema.Api.Modulos.Inventario.Controladores;

[ApiController]
[Route("api/productos")]
public class ProductosController(IInventarioService servicio) : ControllerBase
{
    /// <summary>CU-INV-01 a 04 Catálogo de productos.</summary>
    [HttpGet]
    public Task<List<ProductoDto>> Listar() => servicio.ListarAsync();

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProductoDto>> Obtener(long id) =>
        await servicio.ObtenerAsync(id) is { } dto ? dto : NotFound();
}
