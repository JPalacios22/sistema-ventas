using System.Linq.Expressions;
using VentasSistema.Api.Modulos.Tesoreria.Dtos;

namespace VentasSistema.Api.Modulos.Tesoreria.Servicios;

public class TesoreriaService(SistemaVentasDbContext db) : ITesoreriaService
{
    private static readonly Expression<Func<Caja, CajaDto>> ADto = x => new CajaDto(
        x.IdCaja, x.NombreCaja, x.Estado, x.SaldoInicial);

    public Task<List<CajaDto>> ListarAsync() =>
        db.Cajas.OrderBy(x => x.IdCaja).Select(ADto).ToListAsync();

    public Task<CajaDto?> ObtenerAsync(long id) =>
        db.Cajas.Where(x => x.IdCaja == id).Select(ADto).FirstOrDefaultAsync();

    // --- 1. Cajas ---
    public async Task<CajaDto> CrearCajaAsync(CrearCajaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NombreCaja) || dto.SaldoInicial < 0)
            throw new ArgumentException("Nombre inválido o saldo inicial negativo.");

        var caja = new Caja
        {
            NombreCaja = dto.NombreCaja.Trim(),
            Estado = "ABIERTA",
            SaldoInicial = dto.SaldoInicial
        };
        db.Cajas.Add(caja);
        await db.SaveChangesAsync();
        return new CajaDto(caja.IdCaja, caja.NombreCaja, caja.Estado, caja.SaldoInicial);
    }

    public async Task<CajaDto?> CambiarEstadoCajaAsync(long id)
    {
        var caja = await db.Cajas.FindAsync(id);
        if (caja is null) return null;

        caja.Estado = caja.Estado == "ABIERTA" ? "CERRADA" : "ABIERTA";
        await db.SaveChangesAsync();
        return new CajaDto(caja.IdCaja, caja.NombreCaja, caja.Estado, caja.SaldoInicial);
    }

    // --- 2. Cuentas Bancarias ---
    public Task<List<CuentaBancariaDto>> ListarCuentasBancariasAsync() =>
        db.CuentasBancarias
            .OrderByDescending(x => x.IdCuentaBancaria)
            .Select(x => new CuentaBancariaDto(x.IdCuentaBancaria, x.NumeroCuenta, x.IdBanco, x.SaldoInicial))
            .ToListAsync();

    public async Task<CuentaBancariaDto> CrearCuentaBancariaAsync(CrearCuentaBancariaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NumeroCuenta) || dto.SaldoInicial < 0)
            throw new ArgumentException("Número de cuenta inválido o saldo negativo.");

        var cuenta = new CuentaBancaria
        {
            NumeroCuenta = dto.NumeroCuenta.Trim(),
            IdBanco = dto.IdBanco,
            SaldoInicial = dto.SaldoInicial
        };
        db.CuentasBancarias.Add(cuenta);
        await db.SaveChangesAsync();
        return new CuentaBancariaDto(cuenta.IdCuentaBancaria, cuenta.NumeroCuenta, cuenta.IdBanco, cuenta.SaldoInicial);
    }

    // --- 3. Movimientos de Dinero ---
    public Task<List<MovimientoDineroDto>> ListarMovimientosAsync() =>
        db.MovimientosDinero
            .OrderByDescending(x => x.IdMovimientoDinero)
            .Take(100)
            .Select(x => new MovimientoDineroDto(x.IdMovimientoDinero, x.IdCaja, x.IdCuentaBancaria, x.TipoOperacion, x.Monto, x.FechaHora))
            .ToListAsync();

    public async Task<MovimientoDineroDto> RegistrarMovimientoAsync(CrearMovimientoDto dto)
    {
        if (dto.Monto <= 0)
            throw new ArgumentException("El monto debe ser mayor a 0.");

        bool tieneCaja = dto.IdCaja.HasValue;
        bool tieneBanco = dto.IdCuentaBancaria.HasValue;
        if (tieneCaja == tieneBanco)
            throw new ArgumentException("El movimiento debe elegir exclusivamente una Caja o una Cuenta Bancaria.");

        var mov = new MovimientoDinero
        {
            IdCaja = dto.IdCaja,
            IdCuentaBancaria = dto.IdCuentaBancaria,
            TipoOperacion = dto.TipoOperacion.ToUpperInvariant(),
            Monto = dto.Monto,
            FechaHora = DateTime.Now
        };
        db.MovimientosDinero.Add(mov);
        await db.SaveChangesAsync();
        return new MovimientoDineroDto(mov.IdMovimientoDinero, mov.IdCaja, mov.IdCuentaBancaria, mov.TipoOperacion, mov.Monto, mov.FechaHora);
    }

    // --- 4. Cartera de Cobranza ---
    public Task<List<CarteraCobranzaDto>> ListarCarteraAsync() =>
        db.CarterasCobranza
            .OrderByDescending(x => x.IdCarteraCobranza)
            .Select(x => new CarteraCobranzaDto(x.IdCarteraCobranza, x.IdCuentaCobrar, x.NivelRiesgo))
            .ToListAsync();

    public async Task<CarteraCobranzaDto?> ActualizarRiesgoCarteraAsync(long id, string nivelRiesgo)
    {
        var cartera = await db.CarterasCobranza.FindAsync(id);
        if (cartera is null) return null;

        cartera.NivelRiesgo = nivelRiesgo.ToUpperInvariant();
        await db.SaveChangesAsync();
        return new CarteraCobranzaDto(cartera.IdCarteraCobranza, cartera.IdCuentaCobrar, cartera.NivelRiesgo);
    }

// --- 5. Proyección de Flujo ---
    public async Task<List<ProyeccionFlujoDto>> ListarProyeccionesAsync()
    {
        var lista = await db.ProyeccionesFlujo
            .OrderByDescending(x => x.IdProyeccionFlujo)
            .ToListAsync();

        return lista.Select(x => new ProyeccionFlujoDto(
            x.IdProyeccionFlujo,
            DateOnly.FromDateTime(x.Periodo),
            x.LiquidezProyectada,
            x.IdCaja,
            x.IdCuentaBancaria)).ToList();
    }

    public async Task<ProyeccionFlujoDto> CalcularProyeccionAsync(CrearProyeccionDto dto)
    {
        var totalCajas = await db.Cajas.SumAsync(x => x.SaldoInicial);
        var totalBancos = await db.CuentasBancarias.SumAsync(x => x.SaldoInicial);
        var cobros = await db.MovimientosDinero.Where(x => x.TipoOperacion == "COBRO").SumAsync(x => (decimal?)x.Monto) ?? 0m;
        var salidas = await db.MovimientosDinero.Where(x => x.TipoOperacion != "COBRO").SumAsync(x => (decimal?)x.Monto) ?? 0m;

        var proy = new ProyeccionFlujo
        {
            Periodo = dto.Periodo.ToDateTime(TimeOnly.MinValue),
            LiquidezProyectada = totalCajas + totalBancos + cobros - salidas,
            IdCaja = dto.IdCaja,
            IdCuentaBancaria = dto.IdCuentaBancaria
        };
        db.ProyeccionesFlujo.Add(proy);
        await db.SaveChangesAsync();
        return new ProyeccionFlujoDto(proy.IdProyeccionFlujo, DateOnly.FromDateTime(proy.Periodo), proy.LiquidezProyectada, proy.IdCaja, proy.IdCuentaBancaria);
    }
    // --- Métodos de integración con otros módulos ---
    public Task<Turno?> ObtenerTurnoAbiertoAsync(long idEmpleado) =>
        throw new NotImplementedException("CU-TES-02: pendiente del grupo de Tesoreria.");

    public Task<long> RegistrarCobroAsync(long idFactura, long idFormaPago, decimal monto, long? idCaja, long? idCuentaBancaria, string? referenciaBancaria) =>
        throw new NotImplementedException("CU-TES-04: pendiente del grupo de Tesoreria.");

    public Task<long> DevolverDineroAsync(long idDevolucion, decimal monto, long? idCaja, long? idCuentaBancaria) =>
        throw new NotImplementedException("CU-TES-05: pendiente del grupo de Tesoreria.");

    public Task<long> RegistrarPagoAsync(decimal monto, long? idCaja, long? idCuentaBancaria) =>
        throw new NotImplementedException("CU-TES-06: pendiente del grupo de Tesoreria.");

    public Task AbrirCarteraAsync(long idCuentaPorCobrar) =>
        throw new NotImplementedException("CU-TES-07: pendiente del grupo de Tesoreria.");
}