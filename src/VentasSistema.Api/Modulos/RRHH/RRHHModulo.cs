using VentasSistema.Api.Modulos.RRHH.Servicios;

namespace VentasSistema.Api.Modulos.RRHH;

public static class RRHHModulo
{
    /// <summary>Registra los servicios del módulo. Program.cs ya llama a este método: agrega aquí tus servicios nuevos.</summary>
    public static IServiceCollection AddRrhh(this IServiceCollection services) =>
        services.AddScoped<IRrhhService, RrhhService>();
}
