using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using VentasSistema.Web;
using VentasSistema.Web.Modulos.Inventario.Servicios;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// El servicio de inventario vive durante toda la sesión WebAssembly y comparte
// los datos de demostración entre sus páginas.
builder.Services.AddScoped<IInventarioDemoService, InventarioDemoService>();

// HttpClient se conserva para los demás módulos, que ya lo utilizan.
var apiUrl = builder.Configuration["ApiUrl"] ?? builder.HostEnvironment.BaseAddress;
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiUrl) });

await builder.Build().RunAsync();
