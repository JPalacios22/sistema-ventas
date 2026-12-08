using VentasSistema.Api.Modulos.Reportes.Servicios;

namespace VentasSistema.Api.Modulos.Reportes;

public static class ReportesModulo
{
    /// <summary>Registra los servicios del módulo. Program.cs ya llama a este método: agrega aquí tus servicios nuevos.</summary>
    public static IServiceCollection AddReportes(this IServiceCollection services) =>
        services.AddScoped<IReportesService, ReportesService>();
}
