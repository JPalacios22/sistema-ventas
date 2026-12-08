using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using VentasSistema.Web;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Todas las páginas llaman a la API con este HttpClient (URL en wwwroot/appsettings.json).
var apiUrl = builder.Configuration["ApiUrl"] ?? throw new InvalidOperationException("Falta ApiUrl en wwwroot/appsettings.json.");
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiUrl) });

await builder.Build().RunAsync();
