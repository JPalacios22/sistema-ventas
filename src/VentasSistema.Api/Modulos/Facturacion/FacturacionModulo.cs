using VentasSistema.Api.Modulos.Facturacion.Servicios;

namespace VentasSistema.Api.Modulos.Facturacion;

public static class FacturacionModulo
{
    /// <summary>Registra los servicios del módulo. Program.cs ya llama a este método: agrega aquí tus servicios nuevos.</summary>
    public static IServiceCollection AddFacturacion(this IServiceCollection services) =>
        services.AddScoped<IFacturacionService, FacturacionService>();
}
