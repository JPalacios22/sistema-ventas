using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace VentasSistema.Api.Modulos.Reportes.Servicios;

// No se acepta un id/rol proporcionado por el navegador como identidad.
public class AccesoReportes(SistemaVentasDbContext db, IWebHostEnvironment entorno, IConfiguration config, LimiteConsultasReportes limite)
    : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var http = context.HttpContext;
        long id = 0;
        if (http.User.Identity?.IsAuthenticated == true)
            long.TryParse(http.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? http.User.FindFirstValue("sub"), out id);
        // Puente explícito, solo en Development, hasta que RRHH conecte la autenticación común.
        if (id <= 0 && entorno.IsDevelopment()) id = config.GetValue<long>("Reportes:UsuarioDesarrollo");
        if (id <= 0)
        {
            context.Result = new UnauthorizedObjectResult(new { mensaje = "Inicia sesión para consultar reportes. La API requiere la identidad autenticada de RRHH." });
            return;
        }
        var usuario = await db.Usuarios.AsNoTracking().Include(x => x.Rol)
            .FirstOrDefaultAsync(x => x.IdUsuario == id && x.Estado == "ACTIVO" && x.Rol.Estado);
        if (usuario is null)
        {
            context.Result = new ObjectResult(new { mensaje = "El usuario o su rol no está activo." }) { StatusCode = 403 };
            return;
        }
        http.Items["Reportes.Usuario"] = usuario;
        if (context.ActionDescriptor.RouteValues["action"] is "Consultar" or "Descargar" && !limite.Admitir(id, DateTime.UtcNow))
        {
            http.Response.Headers.RetryAfter = "60";
            context.Result = new ObjectResult(new { mensaje = "Se permiten hasta 30 consultas o exportaciones por minuto. Espera un minuto e inténtalo de nuevo." }) { StatusCode = 429 };
            return;
        }
        await next();
    }
}
