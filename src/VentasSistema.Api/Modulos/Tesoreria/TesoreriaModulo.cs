using VentasSistema.Api.Modulos.Tesoreria.Servicios;

namespace VentasSistema.Api.Modulos.Tesoreria;

public static class TesoreriaModulo
{
    /// <summary>Registra los servicios del módulo. Program.cs ya llama a este método: agrega aquí tus servicios nuevos.</summary>
    public static IServiceCollection AddTesoreria(this IServiceCollection services) =>
        services.AddScoped<ITesoreriaService, TesoreriaService>();
}
