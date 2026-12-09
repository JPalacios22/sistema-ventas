using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using VentasSistema.Api.Modulos.Reportes.Dtos;

namespace VentasSistema.Api.Modulos.Reportes.Servicios;

public class AnaliticaReportes(SistemaVentasDbContext db, FuentesReportes fuentes)
{
    public static bool EsAdmin(Usuario u) => u.Rol.Nombre.Equals("ADMINISTRADOR", StringComparison.OrdinalIgnoreCase);

    public async Task<SeguridadLimites> Validar(Usuario u, ReportesCatalogo catalogo, ConsultaReporteDto f, bool exportar)
    {
        if (!catalogo.Activo) throw new ArgumentException("El reporte está inactivo.");
        if (f.FechaInicio == default || f.FechaFin < f.FechaInicio || f.FechaFin == DateOnly.MaxValue)
            throw new ArgumentException("Selecciona un período válido; la fecha final debe ser igual o posterior a la inicial.");
        var regla = await db.SeguridadLimites.AsNoTracking().FirstOrDefaultAsync(x => x.IdCatalogo == catalogo.IdReportesCatalogo && x.IdRol == u.IdRol);
        if (regla is { Estado: false } || regla is null && !EsAdmin(u)) throw new UnauthorizedAccessException("Tu rol no tiene acceso a este reporte.");
        regla ??= new SeguridadLimites { RangoMaximoDias = 366, PermisoExportar = true, EnmascararDatosSensibles = false };
        if (f.FechaFin.DayNumber - f.FechaInicio.DayNumber + 1 > regla.RangoMaximoDias)
            throw new ArgumentException($"Tu rol permite consultar hasta {regla.RangoMaximoDias} días.");
        if (exportar && !regla.PermisoExportar) throw new UnauthorizedAccessException("Tu rol no puede exportar este reporte.");
        return regla;
    }

    public async Task<ResultadoReporteDto> Generar(Usuario usuario, ConsultaReporteDto f, string? ip)
    {
        var catalogo = await db.ReportesCatalogo.Include(x => x.Modulo).FirstOrDefaultAsync(x => x.IdReportesCatalogo == f.IdCatalogo)
            ?? throw new ArgumentException("Selecciona un reporte del catálogo.");
        SeguridadLimites regla;
        try { regla = await Validar(usuario, catalogo, f, false); }
        catch (Exception e) when (e is ArgumentException or UnauthorizedAccessException)
        {
            await Auditar(usuario.IdUsuario, null, catalogo.Modulo.Nombre, "ACCESO_DENEGADO", ip, e.Message);
            throw;
        }
        var tipo = FuentesReportes.Tipo(catalogo.CodigoReporte);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { f, usuario.IdUsuario, usuario.IdRol, regla.EnmascararDatosSensibles }))));
        var ahora = DateTime.Now;
        var cache = await db.SistemaCache.FirstOrDefaultAsync(x => x.IdCatalogo == f.IdCatalogo && x.HashConsulta == hash);
        var desdeCache = cache is not null && cache.FechaExpiracion > ahora;
        var filas = !desdeCache ? await fuentes.Leer(tipo, f, regla.EnmascararDatosSensibles)
            : JsonSerializer.Deserialize<List<FilaReporteDto>>(cache!.DatosJson) ?? [];
        await using var tx = await db.Database.BeginTransactionAsync();
        var reporte = new Reporte { IdCatalogo = f.IdCatalogo, IdUsuario = usuario.IdUsuario, FechaGeneracion = ahora };
        db.Reportes.Add(reporte);
        await db.SaveChangesAsync();
        db.FiltrosReporte.Add(new FiltroReporte { IdReporte = reporte.IdReporte, IdModulo = catalogo.IdModulo,
            FechaInicio = f.FechaInicio, FechaFin = f.FechaFin,
            CriteriosExtra = JsonSerializer.Serialize(new InstantaneaReporteDto(f, filas)) });
        foreach (var fila in filas)
            db.DetallesReporte.Add(new DetalleReporte { IdReporte = reporte.IdReporte, CodigoReferencia = fila.Referencia,
                DescripcionMovimiento = fila.Descripcion.Length > 255 ? fila.Descripcion[..255] : fila.Descripcion,
                Cantidad = fila.Cantidad, ValorTotal = fila.Valor, IdVenta = tipo == "VTA" ? fila.Id : null,
                IdFactura = tipo == "FAC" ? fila.Id : null, IdCliente = fila.IdCliente, IdCaja = fila.IdCaja,
                IdKardex = fila.IdKardex, IdOperacionContab = tipo == "CON" ? fila.Id : null });
        if (cache is null)
            db.SistemaCache.Add(new SistemaCache { IdCatalogo = f.IdCatalogo, HashConsulta = hash,
                DatosJson = JsonSerializer.Serialize(filas), FechaCreacion = ahora, FechaExpiracion = ahora.AddMinutes(10) });
        else
        {
            cache.FrecuenciaConsulta++;
            if (!desdeCache)
            {
                cache.DatosJson = JsonSerializer.Serialize(filas);
                cache.FechaCreacion = ahora;
                cache.FechaExpiracion = ahora.AddMinutes(10);
            }
        }
        var empleado = await db.Empleados.AsNoTracking().Where(x => x.IdPersona == usuario.IdPersona)
            .Select(x => (long?)x.IdEmpleado).FirstOrDefaultAsync();
        if (empleado is not null) db.LogsReporte.Add(new LogReporte { IdEmpleado = empleado.Value,
            TipoReporte = catalogo.CodigoReporte, ParametrosFiltro = JsonSerializer.Serialize(f), FechaGeneracion = ahora });
        db.AuditoriasAcceso.Add(new AuditoriaAcceso { IdUsuario = usuario.IdUsuario, IdReporte = reporte.IdReporte,
            ModuloConsultado = catalogo.Modulo.Nombre, TipoAccion = "FILTRADO", IpOrigen = ip, FechaHora = ahora });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return new ResultadoReporteDto(reporte.IdReporte, catalogo.NombreReporte, catalogo.Modulo.Nombre,
            f.FechaInicio, f.FechaFin, ahora, desdeCache, FuentesReportes.Unidad(tipo), filas,
            filas.Sum(x => x.Valor), filas.Sum(x => x.Cantidad));
    }

    public async Task<ResultadoReporteDto?> Recuperar(Usuario u, long id, bool exportar)
    {
        var r = await db.Reportes.AsNoTracking().Include(x => x.Catalogo).ThenInclude(x => x.Modulo)
            .Include(x => x.Detalles).FirstOrDefaultAsync(x => x.IdReporte == id && x.IdUsuario == u.IdUsuario);
        if (r is null) return null;
        var filtro = await db.FiltrosReporte.AsNoTracking().FirstAsync(x => x.IdReporte == id);
        var instantanea = JsonSerializer.Deserialize<InstantaneaReporteDto>(filtro.CriteriosExtra ?? "null")
            ?? throw new ArgumentException("Este reporte antiguo no conserva una instantánea. Genera una nueva consulta.");
        var f = instantanea.Consulta;
        var regla = await Validar(u, r.Catalogo, f, exportar);
        var tipo = FuentesReportes.Tipo(r.Catalogo.CodigoReporte);
        // Reaplicar protección si las reglas cambiaron después de crear el historial.
        var ocultar = regla.EnmascararDatosSensibles && tipo is "CLI" or "RRH" or "VTA" or "FAC";
        var filas = instantanea.Filas.Select(x => x with { Descripcion = ocultar ? "Datos protegidos" : x.Descripcion,
            Valor = regla.EnmascararDatosSensibles && tipo == "RRH" ? 0 : x.Valor }).ToList();
        return new ResultadoReporteDto(r.IdReporte, r.Catalogo.NombreReporte, r.Catalogo.Modulo.Nombre,
            filtro.FechaInicio, filtro.FechaFin, r.FechaGeneracion, false, FuentesReportes.Unidad(tipo), filas,
            filas.Sum(x => x.Valor), filas.Sum(x => x.Cantidad));
    }

    public async Task Auditar(long usuario, long? reporte, string modulo, string accion, string? ip, string? alerta = null)
    {
        db.AuditoriasAcceso.Add(new AuditoriaAcceso { IdUsuario = usuario, IdReporte = reporte,
            ModuloConsultado = modulo, TipoAccion = accion, IpOrigen = ip,
            AlertaGenerada = alerta is { Length: > 150 } ? alerta[..150] : alerta });
        await db.SaveChangesAsync();
    }
}
