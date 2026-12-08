using VentasSistema.Api.Modulos.Clientes.Dtos;

namespace VentasSistema.Api.Modulos.Clientes.Servicios;

/// <summary>Contrato público del módulo Clientes: es lo único que usan los otros módulos.
/// Casos de uso: docs/casos-de-uso.md §3.4.</summary>
public interface IClientesService
{
    /// <summary>CU-CLI-06 Buscar clientes.</summary>
    Task<List<ClienteDto>> ListarAsync();

    Task<ClienteDto?> ObtenerAsync(long id);

    /// <summary>CU-CLI-05. Ventas: descuento sugerido según la categoría del cliente.</summary>
    Task<decimal> ObtenerDescuentoBaseAsync(long idCliente);

    /// <summary>CU-CLI-01. También lo usan RRHH (empleados) e Inventario (proveedores). Devuelve id_persona.</summary>
    Task<long> RegistrarPersonaAsync(Persona persona);
}
