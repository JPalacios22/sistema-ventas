using VentasSistema.Api.Modulos.Ventas.Dtos;

namespace VentasSistema.Api.Modulos.Ventas.Servicios;

/// <summary>Contrato público del módulo Ventas: es lo único que usan los otros módulos.
/// Casos de uso: docs/casos-de-uso.md §3.2.</summary>
public interface IVentasService
{
    /// <summary>CU-VEN-08 Buscar ventas por cliente y CU-VEN-10 Obtener ventas por turno.</summary>
    Task<List<VentaDto>> ListarAsync(long? idCliente, long? idTurno);

    Task<VentaDto?> ObtenerAsync(long id);
}
