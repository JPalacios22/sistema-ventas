using Microsoft.AspNetCore.Mvc;
using VentasSistema.Api.Modulos.Tesoreria.Dtos;
using VentasSistema.Api.Modulos.Tesoreria.Servicios;

namespace VentasSistema.Api.Modulos.Tesoreria.Controladores;

[ApiController]
[Route("api/tesoreria")]
public class TesoreriaController(ITesoreriaService servicio) : ControllerBase
{
    [HttpPost("cajas")]
    public Task<CajaDto> CrearCaja([FromBody] CrearCajaDto dto) => servicio.CrearCajaAsync(dto);

    [HttpPut("cajas/{id:long}/estado")]
    public async Task<ActionResult<CajaDto>> CambiarEstadoCaja(long id) =>
        await servicio.CambiarEstadoCajaAsync(id) is { } dto ? dto : NotFound();

    [HttpGet("cuentas-bancarias")]
    public Task<List<CuentaBancariaDto>> ListarCuentas() => servicio.ListarCuentasBancariasAsync();

    [HttpPost("cuentas-bancarias")]
    public Task<CuentaBancariaDto> CrearCuenta([FromBody] CrearCuentaBancariaDto dto) => servicio.CrearCuentaBancariaAsync(dto);

    [HttpGet("movimientos")]
    public Task<List<MovimientoDineroDto>> ListarMovimientos() => servicio.ListarMovimientosAsync();

    [HttpPost("movimientos")]
    public Task<MovimientoDineroDto> RegistrarMovimiento([FromBody] CrearMovimientoDto dto) => servicio.RegistrarMovimientoAsync(dto);

    [HttpGet("cartera")]
    public Task<List<CarteraCobranzaDto>> ListarCartera() => servicio.ListarCarteraAsync();

    [HttpPut("cartera/{id:long}/riesgo")]
    public async Task<ActionResult<CarteraCobranzaDto>> ActualizarRiesgo(long id, [FromBody] ActualizarRiesgoDto dto) =>
        await servicio.ActualizarRiesgoCarteraAsync(id, dto.NivelRiesgo) is { } res ? res : NotFound();

    [HttpGet("proyecciones")]
    public Task<List<ProyeccionFlujoDto>> ListarProyecciones() => servicio.ListarProyeccionesAsync();

    [HttpPost("proyecciones")]
    public Task<ProyeccionFlujoDto> CalcularProyeccion([FromBody] CrearProyeccionDto dto) => servicio.CalcularProyeccionAsync(dto);
}