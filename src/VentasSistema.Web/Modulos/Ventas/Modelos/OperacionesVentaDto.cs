namespace VentasSistema.Web.Modulos.Ventas.Modelos;

// Cuerpos de las rutas que el grupo de Ventas va a crear en la API.
// Si la API las define con otros nombres, cámbialos aquí y en las páginas.

/// <summary>POST api/ventas — CU-VEN-01 Crear venta (queda en BORRADOR). Responde con el VentaDto creado.</summary>
public record CrearVentaDto(long IdCliente, List<DetalleNuevoDto> Detalles);

public record DetalleNuevoDto(long IdProducto, int Cantidad, decimal PorcentajeDescuento);

/// <summary>POST api/ventas/{id}/confirmar — CU-VEN-06 Confirmar venta con sus pagos.</summary>
public record ConfirmarVentaDto(List<PagoDto> Pagos);

/// <summary>IdFormaPago de la tabla forma_pago: 1 EFECTIVO, 2 TRANSFERENCIA, 3 TARJETA.</summary>
public record PagoDto(int IdFormaPago, decimal Monto);

/// <summary>POST api/ventas/{id}/anular — CU-VEN-07 Anular venta.</summary>
public record AnularVentaDto(string Motivo);
