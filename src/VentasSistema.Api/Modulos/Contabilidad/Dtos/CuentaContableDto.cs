namespace VentasSistema.Api.Modulos.Contabilidad.Dtos;

public record CuentaContableDto(long IdCuentaContable, string Codigo, string Nombre, string Tipo, string Naturaleza, bool Estado);
