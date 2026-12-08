using System.Linq.Expressions;
using VentasSistema.Api.Modulos.RRHH.Dtos;

namespace VentasSistema.Api.Modulos.RRHH.Servicios;

public class RrhhService(SistemaVentasDbContext db) : IRrhhService
{
    private static readonly Expression<Func<Empleado, EmpleadoDto>> ADto = x => new EmpleadoDto(
        x.IdEmpleado, x.CodigoEmpleado, x.Persona.NombresRazonSocial, x.Persona.Apellidos, x.Cargo.Nombre, x.Departamento.Nombre, x.Estado);

    public Task<List<EmpleadoDto>> ListarAsync() =>
        db.Empleados
            .OrderBy(x => x.CodigoEmpleado)
            .Select(ADto)
            .ToListAsync();

    public Task<EmpleadoDto?> ObtenerAsync(long id) =>
        db.Empleados.Where(x => x.IdEmpleado == id).Select(ADto).FirstOrDefaultAsync();

    public Task<bool> TienePermisoAsync(long idUsuario, string modulo, string accion) =>
        throw new NotImplementedException("CU-RRH-10: pendiente del grupo de RRHH.");

    public Task<Empleado?> ObtenerEmpleadoDeUsuarioAsync(long idUsuario) =>
        throw new NotImplementedException("CU-RRH-01: pendiente del grupo de RRHH.");
}
