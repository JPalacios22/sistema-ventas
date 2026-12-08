namespace VentasSistema.Web.Modulos.Clientes.Modelos;

// Copia de ClienteDto de la API (src/VentasSistema.Api/Modulos/Clientes/Dtos). Si cambia allá, cámbialo aquí.
public record ClienteDto(long IdCliente, string NumeroIdentificacion, string NombresRazonSocial, string? Apellidos, string Categoria, decimal LimiteCredito, bool Activo);
