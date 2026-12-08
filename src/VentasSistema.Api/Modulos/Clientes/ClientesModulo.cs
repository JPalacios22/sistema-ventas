using VentasSistema.Api.Modulos.Clientes.Servicios;

namespace VentasSistema.Api.Modulos.Clientes;

public static class ClientesModulo
{
    /// <summary>Registra los servicios del módulo. Program.cs ya llama a este método: agrega aquí tus servicios nuevos.</summary>
    public static IServiceCollection AddClientes(this IServiceCollection services) =>
        services.AddScoped<IClientesService, ClientesService>();
}
