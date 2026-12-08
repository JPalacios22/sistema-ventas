namespace VentasSistema.Api.Modulos.Ventas.Dtos;

public record VentaDto(long IdVenta, DateTime Fecha, string Estado, long IdCliente, string Cliente, long IdTurno);
