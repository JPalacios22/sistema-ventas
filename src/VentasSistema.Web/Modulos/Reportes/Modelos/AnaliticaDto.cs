using System.ComponentModel.DataAnnotations;

namespace VentasSistema.Web.Modulos.Reportes.Modelos;

public class ConsultaReporteDto
{
    [Range(1, long.MaxValue)] public long IdCatalogo { get; set; }
    public DateOnly FechaInicio { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(-29));
    public DateOnly FechaFin { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [StringLength(100)] public string? Busqueda { get; set; }
    [StringLength(30)] public string? Estado { get; set; }
    public long? IdCliente { get; set; }
    public long? IdTurno { get; set; }
    public long? IdProducto { get; set; }
    public long? IdAlmacen { get; set; }
}

public record FilaReporteDto(long Id, DateTime Fecha, string Referencia, string Descripcion,
    string Estado, int Cantidad, decimal Valor, long? IdCliente = null, long? IdTurno = null,
    long? IdProducto = null, long? IdAlmacen = null, long? IdKardex = null, long? IdCaja = null)
{
    public FilaReporteDto() : this(0, default, "", "", "", 0, 0) { }
}
public record ResultadoReporteDto(long IdReporte, string Nombre, string Modulo, DateOnly Inicio,
    DateOnly Fin, DateTime Generado, bool DesdeCache, string UnidadValor, List<FilaReporteDto> Filas,
    decimal Total, int Unidades);
public record InstantaneaReporteDto(ConsultaReporteDto Consulta, List<FilaReporteDto> Filas);
public record HistorialReporteDto(long Id, string Nombre, DateTime Fecha, string Formato, string Estado);
public record AuditoriaReporteDto(long Id, string Usuario, DateTime Fecha, string Modulo, string Accion, string? Ip, string? Alerta);
public record OpcionReporteDto(long Id, string Nombre);
public record SesionReporteDto(string Usuario, string Rol, bool Administrador);
public record CacheReporteDto(long Id, string Reporte, DateTime Expira, int Consultas);
public record ReglaReporteDto(long Id, long IdCatalogo, long IdRol, int Dias, bool Exportar, bool Enmascarar, bool Activo);
public class GuardarReglaDto
{
    [Range(1, long.MaxValue)] public long IdCatalogo { get; set; }
    [Range(1, long.MaxValue)] public long IdRol { get; set; }
    [Range(1, 3660)] public int Dias { get; set; } = 30;
    public bool Exportar { get; set; }
    public bool Enmascarar { get; set; } = true;
    public bool Activo { get; set; } = true;
}
public record ProgramacionReporteDto(long Id, long IdCatalogo, string Reporte, TimeOnly Hora,
    string Frecuencia, string Estado, DateTime? UltimaEjecucion);
public class GuardarProgramacionDto
{
    [Range(1, long.MaxValue)] public long IdCatalogo { get; set; }
    public TimeOnly Hora { get; set; } = new(8, 0);
    [RegularExpression("^(DIARIA|SEMANAL|MENSUAL)$")] public string Frecuencia { get; set; } = "DIARIA";
}
