namespace VentasSistema.Web.Modulos.Tesoreria.Modelos;

// Copia de CajaDto de la API (src/VentasSistema.Api/Modulos/Tesoreria/Dtos). Si cambia allá, cámbialo aquí.
public record CajaDto(long IdCaja, string NombreCaja, string Estado, decimal SaldoInicial);
