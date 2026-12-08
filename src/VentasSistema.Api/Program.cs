using VentasSistema.Api.Modulos.Clientes;
using VentasSistema.Api.Modulos.Contabilidad;
using VentasSistema.Api.Modulos.Facturacion;
using VentasSistema.Api.Modulos.Inventario;
using VentasSistema.Api.Modulos.Reportes;
using VentasSistema.Api.Modulos.RRHH;
using VentasSistema.Api.Modulos.Tesoreria;
using VentasSistema.Api.Modulos.Ventas;

var builder = WebApplication.CreateBuilder(args);

var conexion = builder.Configuration.GetConnectionString("SistemaVentas")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'SistemaVentas'. Configúrala con dotnet user-secrets (ver README).");
builder.Services.AddDbContext<SistemaVentasDbContext>(o => o.UseMySQL(conexion));

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("OrigenesWeb").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

// Un módulo por grupo: cada grupo registra sus servicios en Modulos/<Módulo>/<Módulo>Modulo.cs, no aquí.
builder.Services
    .AddClientes()
    .AddInventario()
    .AddVentas()
    .AddFacturacion()
    .AddTesoreria()
    .AddContabilidad()
    .AddRrhh()
    .AddReportes();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
app.MapControllers();

app.Run();
