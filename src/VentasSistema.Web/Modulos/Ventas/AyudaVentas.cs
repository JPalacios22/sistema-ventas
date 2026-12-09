using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VentasSistema.Web.Modulos.Ventas;

/// <summary>Formatos y llamadas que comparten las páginas de Ventas y el Inicio.</summary>
public static class AyudaVentas
{
    private static readonly CultureInfo Es = CultureInfo.GetCultureInfo("es-EC");

    public static string Dinero(decimal valor) => (valor < 0 ? "−$" : "$") + Math.Abs(valor).ToString("N2", CultureInfo.InvariantCulture);

    public static string Fecha(DateTime fecha) => fecha.ToString("d MMM yyyy, HH:mm", Es);

    public static string Hoy() => DateTime.Now.ToString("dddd d 'de' MMMM 'de' yyyy", Es);

    public static string Numero(long idVenta) => $"Nº {idVenta:D6}";

    // Estados de la tabla venta (venta_chk_1): BORRADOR, CONFIRMADA, ANULADA.
    public static string EstadoTexto(string estado) => estado switch
    {
        "BORRADOR" => "Borrador",
        "CONFIRMADA" => "Confirmada",
        "ANULADA" => "Anulada",
        _ => estado,
    };

    public static string EstadoClase(string estado) => estado switch
    {
        "BORRADOR" => "estado estado-sin-cobrar",
        "CONFIRMADA" => "estado estado-cobrada",
        "ANULADA" => "estado estado-anulada",
        _ => "estado estado-otro",
    };

    /// <summary>Hace un POST y devuelve la respuesta, o un mensaje que el cajero entiende.
    /// Una ruta que la API aún no tiene responde 404 sin cuerpo: se avisa con el caso de uso pendiente.</summary>
    public static async Task<(HttpResponseMessage? Respuesta, string? Error)> Enviar(HttpClient http, string ruta, object cuerpo, string casoDeUso)
    {
        try
        {
            var respuesta = await http.PostAsJsonAsync(ruta, cuerpo);
            if (respuesta.IsSuccessStatusCode) return (respuesta, null);

            var texto = await respuesta.Content.ReadAsStringAsync();
            if (respuesta.StatusCode == HttpStatusCode.MethodNotAllowed
                || (respuesta.StatusCode == HttpStatusCode.NotFound && string.IsNullOrWhiteSpace(texto)))
                return (null, $"La API todavía no tiene la ruta POST {ruta} ({casoDeUso}).");

            return (null, $"La API no aceptó la operación: {Detalle(texto) ?? respuesta.ReasonPhrase} (código {(int)respuesta.StatusCode}).");
        }
        catch (HttpRequestException)
        {
            return (null, "No se pudo conectar con la API. Revisa que esté en ejecución y vuelve a intentar.");
        }
    }

    // Saca "detail" o "title" de un ProblemDetails; si no es JSON, devuelve el texto tal cual.
    private static string? Detalle(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return null;
        try
        {
            using var json = JsonDocument.Parse(texto);
            foreach (var campo in new[] { "detail", "title" })
                if (json.RootElement.TryGetProperty(campo, out var valor) && valor.GetString() is { Length: > 0 } s) return s;
        }
        catch (JsonException) { }
        return texto.Length > 200 ? texto[..200] : texto;
    }
}
