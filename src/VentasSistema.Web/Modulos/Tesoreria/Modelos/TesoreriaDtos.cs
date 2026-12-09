namespace VentasSistema.Web.Modulos.Tesoreria.Modelos;

public record CrearCajaDto(string NombreCaja, decimal SaldoInicial);

public record CuentaBancariaDto(long IdCuentaBancaria, string NumeroCuenta, long IdBanco, decimal SaldoInicial);
public record CrearCuentaBancariaDto(string NumeroCuenta, long IdBanco, decimal SaldoInicial);

public record MovimientoDineroDto(long IdMovimientoDinero, long? IdCaja, long? IdCuentaBancaria, string TipoOperacion, decimal Monto, DateTime FechaHora);
public record CrearMovimientoDto(long? IdCaja, long? IdCuentaBancaria, string TipoOperacion, decimal Monto);

public record CarteraCobranzaDto(long IdCarteraCobranza, long IdCuentaCobrar, string NivelRiesgo);
public record ActualizarRiesgoDto(string NivelRiesgo);

public record ProyeccionFlujoDto(long IdProyeccionFlujo, DateOnly Periodo, decimal LiquidezProyectada, long? IdCaja, long? IdCuentaBancaria);
public record CrearProyeccionDto(DateOnly Periodo, long? IdCaja, long? IdCuentaBancaria);