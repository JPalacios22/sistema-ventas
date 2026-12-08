namespace VentasSistema.Api.Modulos.Facturacion.Dtos;

public record FacturaDto(long IdFactura, string NumeroComprobante, DateTime FechaEmision, string EstadoFactura, long IdVenta);
