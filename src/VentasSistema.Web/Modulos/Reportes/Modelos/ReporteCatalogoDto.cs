namespace VentasSistema.Web.Modulos.Reportes.Modelos;

// Copia de ReporteCatalogoDto de la API (src/VentasSistema.Api/Modulos/Reportes/Dtos). Si cambia allá, cámbialo aquí.
public record ReporteCatalogoDto(long IdReportesCatalogo, string CodigoReporte, string NombreReporte, string Modulo, bool Activo);
