namespace VentasSistema.Api.Modulos.Clientes.Dtos;

public record ClienteDto(long IdCliente, string NumeroIdentificacion, string NombresRazonSocial, string? Apellidos, string Categoria, decimal LimiteCredito, bool Activo);
