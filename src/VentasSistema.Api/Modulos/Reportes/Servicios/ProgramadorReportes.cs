using VentasSistema.Api.Modulos.Reportes.Dtos;

namespace VentasSistema.Api.Modulos.Reportes.Servicios;

public class ProgramadorReportes(IServiceScopeFactory scopes, IConfiguration config, ILogger<ProgramadorReportes> log) : BackgroundService
{
    public static bool Vencida(EjecucionAutomatica p, DateTime ahora)
    {
        if (p.EstadoProceso != "ACTIVO" || TimeOnly.FromDateTime(ahora) < p.HoraProgramada) return false;
        if (p.UltimaEjecucion is null) return true;
        return p.Frecuencia switch
        {
            "DIARIA" => p.UltimaEjecucion.Value.Date < ahora.Date,
            "SEMANAL" => p.UltimaEjecucion.Value.Date.AddDays(7) <= ahora.Date,
            "MENSUAL" => p.UltimaEjecucion.Value.Date.AddMonths(1) <= ahora.Date,
            _ => false
        };
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!config.GetValue("Reportes:ProgramadorHabilitado", true)) return;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(60));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = scopes.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<SistemaVentasDbContext>();
                var analitica = scope.ServiceProvider.GetRequiredService<AnaliticaReportes>();
                var pendientes = await db.EjecucionesAutomaticas.Include(x => x.Usuario).ThenInclude(x => x.Rol)
                    .Where(x => x.EstadoProceso == "ACTIVO").ToListAsync(stoppingToken);
                foreach (var p in pendientes.Where(x => Vencida(x, DateTime.Now)))
                {
                    if (p.Usuario.Estado != "ACTIVO" || !p.Usuario.Rol.Estado || !AnaliticaReportes.EsAdmin(p.Usuario)) continue;
                    try
                    {
                        var fin = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
                        var inicio = p.Frecuencia == "SEMANAL" ? fin.AddDays(-6) : fin;
                        if (p.Frecuencia == "MENSUAL")
                        {
                            fin = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1).AddDays(-1);
                            inicio = new DateOnly(fin.Year, fin.Month, 1);
                        }
                        await analitica.Generar(p.Usuario, new ConsultaReporteDto { IdCatalogo = p.IdCatalogo, FechaInicio = inicio, FechaFin = fin }, null);
                        await db.EjecucionesAutomaticas.Where(x => x.IdEjecucionAutomatica == p.IdEjecucionAutomatica)
                            .ExecuteUpdateAsync(s => s.SetProperty(x => x.UltimaEjecucion, DateTime.Now), stoppingToken);
                    }
                    catch (Exception e)
                    {
                        // Evitar reintentos permanentes: el administrador puede reactivar la programación.
                        db.ChangeTracker.Clear();
                        await db.EjecucionesAutomaticas.Where(x => x.IdEjecucionAutomatica == p.IdEjecucionAutomatica)
                            .ExecuteUpdateAsync(s => s.SetProperty(x => x.EstadoProceso, "ERROR"), stoppingToken);
                        log.LogError(e, "Falló la programación de reportes {Id}", p.IdEjecucionAutomatica);
                    }
                }
                await db.SistemaCache.Where(x => x.FechaExpiracion <= DateTime.Now).ExecuteDeleteAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception e) { log.LogError(e, "No se pudo ejecutar el ciclo del programador de reportes"); }
        }
    }
}
