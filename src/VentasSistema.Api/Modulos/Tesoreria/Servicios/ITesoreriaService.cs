using VentasSistema.Api.Modulos.Tesoreria.Dtos;

namespace VentasSistema.Api.Modulos.Tesoreria.Servicios;

/// <summary>Contrato público del módulo Tesoreria: es lo único que usan los otros módulos.
/// Casos de uso: docs/casos-de-uso.md §3.5.</summary>
public interface ITesoreriaService
{
    /// <summary>CU-TES-01 Configurar cajas.</summary>
    Task<List<CajaDto>> ListarAsync();

    Task<CajaDto?> ObtenerAsync(long id);

    /// <summary>CU-TES-02. Ventas: turno abierto del vendedor (null si no tiene).</summary>
    Task<Turno?> ObtenerTurnoAbiertoAsync(long idEmpleado);

    /// <summary>CU-TES-04. Ventas y Facturación: registra el pago y su movimiento COBRO. Devuelve id_movimiento_dinero.</summary>
    Task<long> RegistrarCobroAsync(long idFactura, long idFormaPago, decimal monto, long? idCaja, long? idCuentaBancaria, string? referenciaBancaria);

    /// <summary>CU-TES-05. Inventario (devolución) y Ventas (anulación): movimiento DEVOLUCION. Devuelve id_movimiento_dinero.</summary>
    Task<long> DevolverDineroAsync(long idDevolucion, decimal monto, long? idCaja, long? idCuentaBancaria);

    /// <summary>CU-TES-06. RRHH: pago de sueldos (movimiento PAGO). Devuelve id_movimiento_dinero.</summary>
    Task<long> RegistrarPagoAsync(decimal monto, long? idCaja, long? idCuentaBancaria);

    /// <summary>CU-TES-07. Facturación: abre la cartera cuando queda saldo a crédito.</summary>
    Task AbrirCarteraAsync(long idCuentaPorCobrar);
}
