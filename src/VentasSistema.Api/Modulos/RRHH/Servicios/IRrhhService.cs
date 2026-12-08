using VentasSistema.Api.Modulos.RRHH.Dtos;

namespace VentasSistema.Api.Modulos.RRHH.Servicios;

/// <summary>Contrato público del módulo RRHH: es lo único que usan los otros módulos.
/// Casos de uso: docs/casos-de-uso.md §3.7.</summary>
public interface IRrhhService
{
    /// <summary>CU-RRH-01 Gestionar empleados.</summary>
    Task<List<EmpleadoDto>> ListarAsync();

    Task<EmpleadoDto?> ObtenerAsync(long id);

    /// <summary>CU-RRH-10. Todos los módulos: indica si el rol del usuario tiene la acción en el módulo (ej. "VENTAS", "ANULAR").</summary>
    Task<bool> TienePermisoAsync(long idUsuario, string modulo, string accion);

    /// <summary>CU-RRH-01. Ventas y Facturación: empleado asociado al usuario (null si no tiene).</summary>
    Task<Empleado?> ObtenerEmpleadoDeUsuarioAsync(long idUsuario);
}
