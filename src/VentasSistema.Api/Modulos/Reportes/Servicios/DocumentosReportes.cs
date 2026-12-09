using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Xml.Linq;
using VentasSistema.Api.Modulos.Reportes.Dtos;

namespace VentasSistema.Api.Modulos.Reportes.Servicios;

public static class DocumentosReportes
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public static string CeldaCsv(string s)
    {
        // Excel interpreta fórmulas incluso entre comillas.
        if (s.TrimStart().StartsWith('=') || s.TrimStart().StartsWith('+') || s.TrimStart().StartsWith('-') || s.TrimStart().StartsWith('@')) s = "'" + s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }
    public static (byte[] Datos, string Mime, string Extension) Exportar(ResultadoReporteDto r, string formato) => formato switch
    {
        "CSV" => (Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(string.Join("\r\n",
            Filas(r).Select(x => string.Join(";", x.Select(CeldaCsv)))))).ToArray(), "text/csv; charset=utf-8", "csv"),
        "EXCEL" => (Excel(r), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx"),
        "PDF" => (Pdf(r), "application/pdf", "pdf"),
        "HTML" => (Encoding.UTF8.GetBytes("<!doctype html><html lang='es'><meta charset='utf-8'><title>" + WebUtility.HtmlEncode(r.Nombre) +
            "</title><style>body{font:14px sans-serif;margin:32px}table{border-collapse:collapse;width:100%}td,th{padding:8px;border:1px solid #ddd}th{background:#edf5f4}</style><h1>" +
            WebUtility.HtmlEncode(r.Nombre) + "</h1><p>" + r.Inicio + " — " + r.Fin + " · " + WebUtility.HtmlEncode(r.UnidadValor) +
            "</p><table>" + string.Join("", Filas(r).Select((fila,i) => "<tr>" + string.Join("", fila.Select(v => $"<{(i == 0 ? "th" : "td")}>{WebUtility.HtmlEncode(v)}</{(i == 0 ? "th" : "td")}>")) + "</tr>")) + "</table></html>"), "text/html; charset=utf-8", "html"),
        _ => throw new ArgumentException("Formato válido: PDF, EXCEL, CSV o HTML.")
    };
    private static IEnumerable<string[]> Filas(ResultadoReporteDto r)
    {
        yield return ["Fecha", "Referencia", "Descripción", "Estado", "Cantidad", r.UnidadValor];
        foreach (var f in r.Filas) yield return [f.Fecha.ToString("yyyy-MM-dd HH:mm", Inv), f.Referencia, f.Descripcion, f.Estado, f.Cantidad.ToString(Inv), f.Valor.ToString("F2", Inv)];
    }
    private static byte[] Excel(ResultadoReporteDto r)
    {
        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            void Add(string path, string data) { using var w = new StreamWriter(zip.CreateEntry(path).Open(), new UTF8Encoding(false)); w.Write(data); }
            Add("[Content_Types].xml", "<Types xmlns='http://schemas.openxmlformats.org/package/2006/content-types'><Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/><Default Extension='xml' ContentType='application/xml'/><Override PartName='/xl/workbook.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml'/><Override PartName='/xl/worksheets/sheet1.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml'/></Types>");
            Add("_rels/.rels", "<Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'><Relationship Id='rId1' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument' Target='xl/workbook.xml'/></Relationships>");
            Add("xl/workbook.xml", "<workbook xmlns='http://schemas.openxmlformats.org/spreadsheetml/2006/main' xmlns:r='http://schemas.openxmlformats.org/officeDocument/2006/relationships'><sheets><sheet name='Reporte' sheetId='1' r:id='rId1'/></sheets></workbook>");
            Add("xl/_rels/workbook.xml.rels", "<Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'><Relationship Id='rId1' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet' Target='worksheets/sheet1.xml'/></Relationships>");
            XNamespace n = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
            var rows = Filas(r).Select((fila,i) => new XElement(n + "row", new XAttribute("r", i + 1), fila.Select((valor,j) =>
                new XElement(n + "c", new XAttribute("r", $"{(char)('A' + j)}{i + 1}"), new XAttribute("t", i > 0 && j >= 4 ? "n" : "inlineStr"),
                    i > 0 && j >= 4 ? new XElement(n + "v", valor) : new XElement(n + "is", new XElement(n + "t", valor))))));
            Add("xl/worksheets/sheet1.xml", new XElement(n + "worksheet",
                new XElement(n + "sheetViews", new XElement(n + "sheetView", new XAttribute("workbookViewId", 0), new XElement(n + "pane", new XAttribute("ySplit", 1), new XAttribute("topLeftCell", "A2"), new XAttribute("state", "frozen")))),
                new XElement(n + "cols", new XElement(n + "col", new XAttribute("min", 1), new XAttribute("max", 6), new XAttribute("width", 25), new XAttribute("customWidth", 1))),
                new XElement(n + "sheetData", rows), new XElement(n + "autoFilter", new XAttribute("ref", $"A1:F{r.Filas.Count + 1}"))).ToString());
        }
        return ms.ToArray();
    }
    private static byte[] Pdf(ResultadoReporteDto r)
    {
        // PDF paginado sin dependencias externas. WinAnsi cubre los textos en español.
        var lineas = new List<string> { r.Nombre, $"{r.Inicio:yyyy-MM-dd} al {r.Fin:yyyy-MM-dd}", r.UnidadValor, "" };
        foreach (var f in r.Filas)
        {
            lineas.Add($"{f.Fecha:yyyy-MM-dd}  {f.Referencia}  {f.Estado}  Cant: {f.Cantidad}  Valor: {f.Valor.ToString("F2", Inv)}");
            var texto = f.Descripcion;
            while (texto.Length > 0) { var largo = Math.Min(95, texto.Length); lineas.Add(texto[..largo]); texto = texto[largo..]; }
        }
        lineas.Add($"Registros: {r.Filas.Count} | Total: {r.Total.ToString("F2", Inv)}");
        var paginas = lineas.Chunk(47).ToArray();
        var objetos = new List<string> { "<< /Type /Catalog /Pages 2 0 R >>", "", "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>" };
        var kids = new List<string>();
        foreach (var (pagina,i) in paginas.Select((p,i) => (p,i)))
        {
            int id = objetos.Count + 1; kids.Add($"{id} 0 R");
            objetos.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents {id + 1} 0 R >>");
            string Esc(string s) => s.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)").Replace("\r", " ").Replace("\n", " ");
            var stream = "BT /F1 10 Tf 42 797 Td 15 TL " + string.Join(" ", pagina.Select(l => $"({Esc(l)}) Tj T*")) + $"(Pagina {i+1}/{paginas.Length}) Tj ET";
            objetos.Add($"<< /Length {Encoding.Latin1.GetByteCount(stream)} >>\nstream\n{stream}\nendstream");
        }
        objetos[1] = $"<< /Type /Pages /Count {paginas.Length} /Kids [{string.Join(" ", kids)}] >>";
        using var ms = new MemoryStream();
        void Write(string s) => ms.Write(Encoding.Latin1.GetBytes(s));
        Write("%PDF-1.4\n");
        var offsets = new List<long> { 0 };
        for (int i=0; i<objetos.Count; i++) { offsets.Add(ms.Position); Write($"{i+1} 0 obj\n{objetos[i]}\nendobj\n"); }
        var xref = ms.Position;
        Write($"xref\n0 {offsets.Count}\n0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1)) Write(offset.ToString("D10", Inv) + " 00000 n \n");
        Write($"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF");
        return ms.ToArray();
    }
}
