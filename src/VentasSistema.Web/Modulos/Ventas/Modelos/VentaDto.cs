namespace VentasSistema.Web.Modulos.Ventas.Modelos;

// Copia de VentaDto de la API (src/VentasSistema.Api/Modulos/Ventas/Dtos). Si cambia allá, cámbialo aquí.
public record VentaDto(long IdVenta, DateTime Fecha, string Estado, long IdCliente, string Cliente, long IdTurno);
