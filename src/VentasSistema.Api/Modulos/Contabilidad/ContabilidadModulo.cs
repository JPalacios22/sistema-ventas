using VentasSistema.Api.Modulos.Contabilidad.Servicios;

namespace VentasSistema.Api.Modulos.Contabilidad;

public static class ContabilidadModulo
{
    /// <summary>Registra los servicios del módulo. Program.cs ya llama a este método: agrega aquí tus servicios nuevos.</summary>
    public static IServiceCollection AddContabilidad(this IServiceCollection services) =>
        services.AddScoped<IContabilidadService, ContabilidadService>();
}
