using System.Globalization;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using Microsoft.JSInterop;
using VentasSistema.Web.Modulos.Reportes.Modelos;

namespace VentasSistema.Web.Modulos.Reportes.Paginas;

public partial class ListaReportes
{
    [Inject] private HttpClient Http { get; set; } = default!;
    [Inject] private IJSRuntime JS { get; set; } = default!;
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-EC");
    private List<ReporteCatalogoDto> catalogo = [];
    private SesionReporteDto? sesion;
    private ConsultaReporteDto consulta = new();
    private ResultadoReporteDto? resultado;
    private List<HistorialReporteDto> historial = [];
    private List<AuditoriaReporteDto> auditoria = [];
    private List<ProgramacionReporteDto> programaciones = [];
    private List<ReglaReporteDto> reglas = [];
    private List<OpcionReporteDto> roles = [];
    private List<CacheReporteDto> caches = [];
    private GuardarReglaDto regla = new();
    private GuardarProgramacionDto programacion = new();
    private TimeOnly horaProgramada = new(8, 0);
    private string seccion = "Explorar", formato = "PDF", buscarCatalogo = "";
    private string? error, mensaje;
    private bool cargando = true, ocupado;
    private int pagina = 1;
    private DateOnly auditoriaDesde = DateOnly.FromDateTime(DateTime.Today.AddDays(-29)), auditoriaHasta = DateOnly.FromDateTime(DateTime.Today);
    private IJSObjectReference? js;
    private IEnumerable<string> Secciones => sesion?.Administrador == true ? ["Explorar", "Historial", "Auditoría", "Programación", "Seguridad", "Caché"] : ["Explorar", "Historial"];
    private IEnumerable<ReporteCatalogoDto> CatalogoVisible => catalogo.Where(c => $"{c.NombreReporte} {c.Modulo} {c.CodigoReporte}".Contains(buscarCatalogo, StringComparison.OrdinalIgnoreCase));
    private ReporteCatalogoDto? Seleccionado => catalogo.FirstOrDefault(x => x.IdReportesCatalogo == consulta.IdCatalogo);
    private string Tipo => Seleccionado?.CodigoReporte.Split('-').ElementAtOrDefault(1) ?? "";
    private string NotaFuente => Tipo switch { "CLI" => "Clientes registrados en el período; se muestra el límite de crédito.", "RRH" => "Empleados ingresados en el período; los salarios se ocultan según tu rol.", "INV" => "Kardex físico y valorado: entradas positivas, salidas negativas.", _ => "Máximo 5000 registros por consulta. Los límites de tu rol también se aplican." };
    private int Paginas => Math.Max(1, (int)Math.Ceiling((resultado?.Filas.Count ?? 0) / 25d));
    private IEnumerable<FilaReporteDto> FilasPagina => resultado?.Filas.Skip((pagina - 1) * 25).Take(25) ?? [];
    private static string Sigla(string modulo) => modulo.Length > 2 ? modulo[..2].ToUpperInvariant() : modulo;
    private static string SiNo(bool v) => v ? "Sí" : "No";
    private string NombreCatalogo(long id) => catalogo.FirstOrDefault(x => x.IdReportesCatalogo == id)?.NombreReporte ?? $"#{id}";
    private string NombreRol(long id) => roles.FirstOrDefault(x => x.Id == id)?.Nombre ?? $"#{id}";

    protected override async Task OnInitializedAsync()
    {
        await Ejecutar(async () =>
        {
            catalogo = await Obtener<List<ReporteCatalogoDto>>("api/reportes");
            consulta.IdCatalogo = catalogo.FirstOrDefault(x => x.Activo)?.IdReportesCatalogo ?? 0;
            sesion = await Obtener<SesionReporteDto>("api/reportes/sesion");
        });
        cargando = false;
    }
    private async Task<HttpResponseMessage> Enviar(HttpMethod metodo, string ruta, object? datos = null)
    {
        using var req = new HttpRequestMessage(metodo, ruta);
        // El HttpClient común puede adjuntar el token cuando RRHH implemente el inicio de sesión.
        if (datos is not null) req.Content = JsonContent.Create(datos);
        var response = await Http.SendAsync(req);
        if (response.IsSuccessStatusCode) return response;
        string texto = response.StatusCode switch { System.Net.HttpStatusCode.Unauthorized => "Inicia sesión para consultar reportes. La API debe conectar la autenticación de RRHH.", System.Net.HttpStatusCode.Forbidden => "Tu rol no tiene permiso para esta acción.", _ => "No se pudo completar la operación. Revisa la conexión de la API y la base de datos." };
        try { var detalle = await response.Content.ReadFromJsonAsync<Dictionary<string, System.Text.Json.JsonElement>>(); if (detalle?.TryGetValue("mensaje", out var valor) == true) texto = valor.GetString() ?? texto; } catch (System.Text.Json.JsonException) { }
        response.Dispose();
        throw new InvalidOperationException(texto);
    }
    private async Task<T> Obtener<T>(string ruta) { using var response = await Enviar(HttpMethod.Get, ruta); return (await response.Content.ReadFromJsonAsync<T>())!; }
    private async Task Ejecutar(Func<Task> tarea)
    {
        if (ocupado) return;
        ocupado = true; error = null; mensaje = null;
        try { await tarea(); }
        catch (Exception ex) { error = ex is HttpRequestException ? "No se pudo conectar con la API. Verifica que esté en ejecución y que el certificado sea de confianza." : ex.Message; }
        finally { ocupado = false; }
    }
    private void Elegir(ReporteCatalogoDto c)
    {
        consulta.IdCatalogo = c.IdReportesCatalogo;
        consulta.IdCliente = consulta.IdTurno = consulta.IdProducto = consulta.IdAlmacen = null;
        consulta.Estado = consulta.Busqueda = null;
    }
    private Task Generar() => Ejecutar(async () =>
    {
        if (consulta.FechaFin < consulta.FechaInicio) throw new InvalidOperationException("La fecha final debe ser igual o posterior a la inicial.");
        using var response = await Enviar(HttpMethod.Post, "api/reportes/consultar", consulta);
        resultado = await response.Content.ReadFromJsonAsync<ResultadoReporteDto>(); pagina = 1;
    });
    private async Task Cambiar(string p) { seccion = p; await CargarSeccion(); }
    private Task CargarSeccion() => Ejecutar(CargarDatosSeccion);
    private async Task CargarDatosSeccion()
    {
        switch (seccion)
        {
            case "Historial": historial = await Obtener<List<HistorialReporteDto>>("api/reportes/historial"); break;
            case "Auditoría": auditoria = await Obtener<List<AuditoriaReporteDto>>($"api/reportes/auditoria?desde={auditoriaDesde:yyyy-MM-dd}&hasta={auditoriaHasta:yyyy-MM-dd}"); break;
            case "Programación": programaciones = await Obtener<List<ProgramacionReporteDto>>("api/reportes/programaciones"); break;
            case "Seguridad": roles = await Obtener<List<OpcionReporteDto>>("api/reportes/roles"); reglas = await Obtener<List<ReglaReporteDto>>("api/reportes/seguridad"); break;
            case "Caché": caches = await Obtener<List<CacheReporteDto>>("api/reportes/cache"); break;
        }
    }
    private Task Abrir(long id) => Ejecutar(async () => { resultado = await Obtener<ResultadoReporteDto>($"api/reportes/historial/{id}"); seccion = "Explorar"; pagina = 1; });
    private Task Descargar() => Ejecutar(async () =>
    {
        if (resultado is null) return;
        using var response = await Enviar(HttpMethod.Get, $"api/reportes/historial/{resultado.IdReporte}/documento?formato={formato}");
        js ??= await JS.InvokeAsync<IJSObjectReference>("import", "./Modulos/Reportes/Paginas/ListaReportes.razor.js");
        using var stream = new DotNetStreamReference(await response.Content.ReadAsStreamAsync());
        await js.InvokeVoidAsync("descargar", stream, $"reporte-{resultado.IdReporte}.{(formato == "EXCEL" ? "xlsx" : formato.ToLowerInvariant())}", response.Content.Headers.ContentType?.ToString());
        mensaje = "Documento descargado.";
    });
    private Task Programar() => Ejecutar(async () => { programacion.Hora = horaProgramada; using var response = await Enviar(HttpMethod.Post, "api/reportes/programaciones", programacion); await CargarDatosSeccion(); mensaje = "Programación creada."; });
    private Task Alternar(long id) => Ejecutar(async () => { using var response = await Enviar(HttpMethod.Put, $"api/reportes/programaciones/{id}/estado"); await CargarDatosSeccion(); });
    private Task GuardarRegla() => Ejecutar(async () => { using var response = await Enviar(HttpMethod.Put, "api/reportes/seguridad", regla); await CargarDatosSeccion(); mensaje = "Regla guardada y caché invalidada."; });
    private void Editar(ReglaReporteDto r) => regla = new GuardarReglaDto { IdCatalogo = r.IdCatalogo, IdRol = r.IdRol, Dias = r.Dias, Exportar = r.Exportar, Enmascarar = r.Enmascarar, Activo = r.Activo };
    private Task LimpiarCache() => Ejecutar(async () => { using var response = await Enviar(HttpMethod.Delete, "api/reportes/cache"); await CargarDatosSeccion(); mensaje = "Caché invalidada. La siguiente consulta leerá la base de datos."; });
    public async ValueTask DisposeAsync() { if (js is not null) await js.DisposeAsync(); }
}
