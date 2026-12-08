// Generado: tablas del módulo Reportes. Agrega aquí los DbSet de tu módulo; no toques los de otros.
namespace VentasSistema.Api.Compartido;

public partial class SistemaVentasDbContext
{
    public DbSet<ReportesCatalogo> ReportesCatalogo => Set<ReportesCatalogo>();
    public DbSet<Reporte> Reportes => Set<Reporte>();
    public DbSet<FiltroReporte> FiltrosReporte => Set<FiltroReporte>();
    public DbSet<DetalleReporte> DetallesReporte => Set<DetalleReporte>();
    public DbSet<EjecucionAutomatica> EjecucionesAutomaticas => Set<EjecucionAutomatica>();
    public DbSet<SeguridadLimites> SeguridadLimites => Set<SeguridadLimites>();
    public DbSet<AuditoriaAcceso> AuditoriasAcceso => Set<AuditoriaAcceso>();
    public DbSet<LogReporte> LogsReporte => Set<LogReporte>();
    public DbSet<SistemaCache> SistemaCache => Set<SistemaCache>();
}
