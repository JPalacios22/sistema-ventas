using VentasSistema.Api.Modulos.Inventario.Servicios;

namespace VentasSistema.Api.Modulos.Inventario;

public static class InventarioModulo
{
    /// <summary>Registra los servicios del módulo. Program.cs ya llama a este método: agrega aquí tus servicios nuevos.</summary>
    public static IServiceCollection AddInventario(this IServiceCollection services) =>
        services.AddScoped<IInventarioService, InventarioService>();
}
