// Generado: tablas del módulo RRHH. Agrega aquí los DbSet de tu módulo; no toques los de otros.
namespace VentasSistema.Api.Compartido;

public partial class SistemaVentasDbContext
{
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Cargo> Cargos => Set<Cargo>();
    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<HorarioLaboral> HorariosLaborales => Set<HorarioLaboral>();
    public DbSet<HorarioDia> HorariosDia => Set<HorarioDia>();
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();
    public DbSet<PermisoLaboral> PermisosLaborales => Set<PermisoLaboral>();
    public DbSet<Vacacion> Vacaciones => Set<Vacacion>();
    public DbSet<EvaluacionDesempeno> EvaluacionesDesempeno => Set<EvaluacionDesempeno>();
    public DbSet<PeriodoNomina> PeriodosNomina => Set<PeriodoNomina>();
    public DbSet<NominaEmpleado> NominasEmpleado => Set<NominaEmpleado>();
    public DbSet<MovimientoNomina> MovimientosNomina => Set<MovimientoNomina>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<PermisoSistema> PermisosSistema => Set<PermisoSistema>();
    public DbSet<RolPermisoSistema> RolesPermisosSistema => Set<RolPermisoSistema>();
    public DbSet<ModuloSistema> ModulosSistema => Set<ModuloSistema>();
}
