using VentasSistema.Api.Modulos.Ventas.Servicios;

namespace VentasSistema.Api.Modulos.Ventas;

public static class VentasModulo
{
    /// <summary>Registra los servicios del módulo. Program.cs ya llama a este método: agrega aquí tus servicios nuevos.</summary>
    public static IServiceCollection AddVentas(this IServiceCollection services) =>
        services.AddScoped<IVentasService, VentasService>();
}
