using VentasSistema.Api.Modulos.Tesoreria.Dtos;

namespace VentasSistema.Api.Modulos.Tesoreria.Servicios;

public interface ITesoreriaService
{
    // --- Contratos públicos del equipo (NO cambiar firmas) ---
    Task<List<CajaDto>> ListarAsync();
    Task<CajaDto?> ObtenerAsync(long id);
    Task<Turno?> ObtenerTurnoAbiertoAsync(long idEmpleado);
    Task<long> RegistrarCobroAsync(long idFactura, long idFormaPago, decimal monto, long? idCaja, long? idCuentaBancaria, string? referenciaBancaria);
    Task<long> DevolverDineroAsync(long idDevolucion, decimal monto, long? idCaja, long? idCuentaBancaria);
    Task<long> RegistrarPagoAsync(decimal monto, long? idCaja, long? idCuentaBancaria);
    Task AbrirCarteraAsync(long idCuentaPorCobrar);

    // --- Procesos del módulo Tesorería ---
    Task<CajaDto> CrearCajaAsync(CrearCajaDto dto);
    Task<CajaDto?> CambiarEstadoCajaAsync(long id);
    Task<List<CuentaBancariaDto>> ListarCuentasBancariasAsync();
    Task<CuentaBancariaDto> CrearCuentaBancariaAsync(CrearCuentaBancariaDto dto);
    Task<List<MovimientoDineroDto>> ListarMovimientosAsync();
    Task<MovimientoDineroDto> RegistrarMovimientoAsync(CrearMovimientoDto dto);
    Task<List<CarteraCobranzaDto>> ListarCarteraAsync();
    Task<CarteraCobranzaDto?> ActualizarRiesgoCarteraAsync(long id, string nivelRiesgo);
    Task<List<ProyeccionFlujoDto>> ListarProyeccionesAsync();
    Task<ProyeccionFlujoDto> CalcularProyeccionAsync(CrearProyeccionDto dto);
}