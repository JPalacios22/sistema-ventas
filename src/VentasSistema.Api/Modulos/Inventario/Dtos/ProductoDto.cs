namespace VentasSistema.Api.Modulos.Inventario.Dtos;

public record ProductoDto(long IdProducto, string CodigoSku, string Nombre, string Tipo, decimal PrecioUnitario, decimal TasaIva, bool EstaActivo);
