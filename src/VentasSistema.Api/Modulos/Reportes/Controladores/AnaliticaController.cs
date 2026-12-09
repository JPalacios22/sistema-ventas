using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using VentasSistema.Api.Modulos.Reportes.Dtos;
using VentasSistema.Api.Modulos.Reportes.Servicios;

namespace VentasSistema.Api.Modulos.Reportes.Controladores;

public class ErroresReportes : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not (ArgumentException or UnauthorizedAccessException)) return;
        context.Result = new ObjectResult(new { mensaje = context.Exception.Message })
            { StatusCode = context.Exception is UnauthorizedAccessException ? 403 : 400 };
        context.ExceptionHandled = true;
    }
}

[ApiController]
[Route("api/reportes")]
[ServiceFilter(typeof(AccesoReportes))]
[ServiceFilter(typeof(ErroresReportes))]
public class AnaliticaController(SistemaVentasDbContext db, AnaliticaReportes analitica) : ControllerBase
{
    private Usuario Actual => (Usuario)HttpContext.Items["Reportes.Usuario"]!;
    private string? Ip => HttpContext.Connection.RemoteIpAddress?.ToString();
    private void Administrador()
    {
        if (!AnaliticaReportes.EsAdmin(Actual)) throw new UnauthorizedAccessException("Esta función requiere el rol ADMINISTRADOR.");
    }

    [HttpGet("sesion")]
    public SesionReporteDto Sesion() => new(Actual.NombreUsuario, Actual.Rol.Nombre, AnaliticaReportes.EsAdmin(Actual));

    [HttpPost("consultar")]
    public async Task<ResultadoReporteDto> Consultar(ConsultaReporteDto filtro) => await analitica.Generar(Actual, filtro, Ip);

    [HttpGet("historial")]
    public async Task<List<HistorialReporteDto>> Historial() => await db.Reportes.AsNoTracking()
        .Where(x => x.IdUsuario == Actual.IdUsuario).OrderByDescending(x => x.FechaGeneracion).Take(100)
        .Select(x => new HistorialReporteDto(x.IdReporte, x.Catalogo.NombreReporte, x.FechaGeneracion, x.FormatoSalida, x.Estado)).ToListAsync();

    [HttpGet("historial/{id:long}")]
    public async Task<ActionResult<ResultadoReporteDto>> Detalle(long id)
    {
        var r = await analitica.Recuperar(Actual, id, false);
        if (r is null) return NotFound();
        await analitica.Auditar(Actual.IdUsuario, id, r.Modulo, "CONSULTA", Ip);
        return r;
    }

    [HttpGet("historial/{id:long}/documento")]
    public async Task<IActionResult> Descargar(long id, [FromQuery] string formato = "CSV")
    {
        var r = await analitica.Recuperar(Actual, id, true);
        if (r is null) return NotFound();
        var documento = DocumentosReportes.Exportar(r, formato.ToUpperInvariant());
        var entidad = await db.Reportes.FirstAsync(x => x.IdReporte == id);
        entidad.FormatoSalida = formato.ToUpperInvariant();
        entidad.RutaDocumento = $"/api/reportes/historial/{id}/documento?formato={entidad.FormatoSalida}";
        await analitica.Auditar(Actual.IdUsuario, id, r.Modulo, "EXPORTACION", Ip);
        return File(documento.Datos, documento.Mime, $"reporte-{id}.{documento.Extension}");
    }

    [HttpGet("auditoria")]
    public async Task<List<AuditoriaReporteDto>> Auditoria([FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta)
    {
        Administrador();
        var q = db.AuditoriasAcceso.AsNoTracking();
        if (desde is not null) q = q.Where(x => x.FechaHora >= desde.Value.ToDateTime(TimeOnly.MinValue));
        if (hasta is not null)
        {
            if (hasta == DateOnly.MaxValue) throw new ArgumentException("Fecha final no válida.");
            var fin = hasta.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            q = q.Where(x => x.FechaHora < fin);
        }
        return await q.OrderByDescending(x => x.FechaHora).Take(300)
            .Select(x => new AuditoriaReporteDto(x.IdAuditoriaAcceso, x.Usuario.NombreUsuario, x.FechaHora,
                x.ModuloConsultado, x.TipoAccion, x.IpOrigen, x.AlertaGenerada)).ToListAsync();
    }

    [HttpGet("roles")]
    public async Task<List<OpcionReporteDto>> Roles()
    {
        Administrador();
        return await db.Roles.AsNoTracking().Where(x => x.Estado).Select(x => new OpcionReporteDto(x.IdRol, x.Nombre)).ToListAsync();
    }

    [HttpGet("seguridad")]
    public async Task<List<ReglaReporteDto>> Seguridad()
    {
        Administrador();
        return await db.SeguridadLimites.AsNoTracking().Select(x => new ReglaReporteDto(x.IdSeguridadLimites,
            x.IdCatalogo, x.IdRol, x.RangoMaximoDias, x.PermisoExportar, x.EnmascararDatosSensibles, x.Estado)).ToListAsync();
    }

    [HttpPut("seguridad")]
    public async Task<IActionResult> GuardarRegla(GuardarReglaDto f)
    {
        Administrador();
        if (!await db.ReportesCatalogo.AnyAsync(x => x.IdReportesCatalogo == f.IdCatalogo) || !await db.Roles.AnyAsync(x => x.IdRol == f.IdRol && x.Estado))
            throw new ArgumentException("Elige un reporte y un rol existentes.");
        var r = await db.SeguridadLimites.FirstOrDefaultAsync(x => x.IdCatalogo == f.IdCatalogo && x.IdRol == f.IdRol);
        if (r is null) { r = new SeguridadLimites { IdCatalogo = f.IdCatalogo, IdRol = f.IdRol }; db.SeguridadLimites.Add(r); }
        r.RangoMaximoDias = f.Dias; r.PermisoExportar = f.Exportar; r.EnmascararDatosSensibles = f.Enmascarar; r.Estado = f.Activo;
        // Las consultas guardadas no deben sobrevivir a un cambio de protección.
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.SistemaCache.Where(x => x.IdCatalogo == f.IdCatalogo).ExecuteDeleteAsync();
        await analitica.Auditar(Actual.IdUsuario, null, "REPORTES", "CONSULTA", Ip, "Cambio de reglas de acceso");
        await tx.CommitAsync();
        return NoContent();
    }

    [HttpGet("cache")]
    public async Task<List<CacheReporteDto>> Cache()
    {
        Administrador();
        return await db.SistemaCache.AsNoTracking().OrderByDescending(x => x.FechaCreacion).Take(200)
            .Select(x => new CacheReporteDto(x.IdSistemaCache, x.Catalogo.NombreReporte, x.FechaExpiracion, x.FrecuenciaConsulta)).ToListAsync();
    }

    [HttpDelete("cache")]
    public async Task<IActionResult> LimpiarCache()
    {
        Administrador();
        await db.SistemaCache.ExecuteDeleteAsync();
        await analitica.Auditar(Actual.IdUsuario, null, "REPORTES", "CONSULTA", Ip, "Caché invalidada por administrador");
        return NoContent();
    }

    [HttpGet("programaciones")]
    public async Task<List<ProgramacionReporteDto>> Programaciones()
    {
        Administrador();
        return await db.EjecucionesAutomaticas.AsNoTracking().Where(x => x.IdUsuario == Actual.IdUsuario)
            .Select(x => new ProgramacionReporteDto(x.IdEjecucionAutomatica, x.IdCatalogo, x.Catalogo.NombreReporte,
                x.HoraProgramada, x.Frecuencia, x.EstadoProceso, x.UltimaEjecucion)).ToListAsync();
    }

    [HttpPost("programaciones")]
    public async Task<IActionResult> Programar(GuardarProgramacionDto f)
    {
        Administrador();
        if (!await db.ReportesCatalogo.AnyAsync(x => x.IdReportesCatalogo == f.IdCatalogo && x.Activo))
            throw new ArgumentException("Elige un reporte activo.");
        db.EjecucionesAutomaticas.Add(new EjecucionAutomatica { IdCatalogo = f.IdCatalogo, IdUsuario = Actual.IdUsuario,
            HoraProgramada = f.Hora, Frecuencia = f.Frecuencia });
        await analitica.Auditar(Actual.IdUsuario, null, "REPORTES", "CONSULTA", Ip, "Programación creada");
        return NoContent();
    }

    [HttpPut("programaciones/{id:long}/estado")]
    public async Task<IActionResult> Alternar(long id)
    {
        Administrador();
        var p = await db.EjecucionesAutomaticas.FirstOrDefaultAsync(x => x.IdEjecucionAutomatica == id && x.IdUsuario == Actual.IdUsuario);
        if (p is null) return NotFound();
        p.EstadoProceso = p.EstadoProceso == "ACTIVO" ? "PAUSADO" : "ACTIVO";
        await analitica.Auditar(Actual.IdUsuario, null, "REPORTES", "CONSULTA", Ip, "Programación " + p.EstadoProceso);
        return NoContent();
    }
}
