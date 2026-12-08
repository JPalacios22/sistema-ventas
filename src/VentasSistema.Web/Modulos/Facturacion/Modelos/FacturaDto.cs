namespace VentasSistema.Web.Modulos.Facturacion.Modelos;

// Copia de FacturaDto de la API (src/VentasSistema.Api/Modulos/Facturacion/Dtos). Si cambia allá, cámbialo aquí.
public record FacturaDto(long IdFactura, string NumeroComprobante, DateTime FechaEmision, string EstadoFactura, long IdVenta);
