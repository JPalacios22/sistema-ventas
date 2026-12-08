using VentasSistema.Api.Modulos.Contabilidad.Dtos;

namespace VentasSistema.Api.Modulos.Contabilidad.Servicios;

/// <summary>Contrato público del módulo Contabilidad: es lo único que usan los otros módulos.
/// Casos de uso: docs/casos-de-uso.md §3.6.</summary>
public interface IContabilidadService
{
    /// <summary>CU-CON-02 Gestionar plan de cuentas.</summary>
    Task<List<CuentaContableDto>> ListarAsync();

    Task<CuentaContableDto?> ObtenerAsync(long id);

    /// <summary>CU-CON-04. Ventas antes de confirmar: indica si hay un período ABIERTO para esa fecha.</summary>
    Task<bool> PeriodoAbiertoAsync(DateOnly fecha);

    /// <summary>CU-CON-06. Facturación al emitir: operación y asiento de la venta.</summary>
    Task RegistrarVentaAsync(long idFactura);

    /// <summary>CU-CON-09. Ventas al anular: contra-asiento de la venta.</summary>
    Task RevertirVentaAsync(long idFactura);

    /// <summary>CU-CON-06. Tesorería: asiento de un cobro, pago o devolución.</summary>
    Task RegistrarMovimientoDineroAsync(long idMovimientoDinero);

    /// <summary>CU-CON-06. RRHH: asiento de la nómina de un empleado.</summary>
    Task RegistrarNominaAsync(long idNominaEmpleado);

    /// <summary>CU-CON-06. Inventario: asiento de la compra al recibir una reposición.</summary>
    Task RegistrarCompraAsync(long idReposicion);
}
