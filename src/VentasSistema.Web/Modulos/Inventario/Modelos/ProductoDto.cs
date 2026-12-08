namespace VentasSistema.Web.Modulos.Inventario.Modelos;

// Copia de ProductoDto de la API (src/VentasSistema.Api/Modulos/Inventario/Dtos). Si cambia allá, cámbialo aquí.
public record ProductoDto(long IdProducto, string CodigoSku, string Nombre, string Tipo, decimal PrecioUnitario, decimal TasaIva, bool EstaActivo);
