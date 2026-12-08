namespace VentasSistema.Web.Modulos.Contabilidad.Modelos;

// Copia de CuentaContableDto de la API (src/VentasSistema.Api/Modulos/Contabilidad/Dtos). Si cambia allá, cámbialo aquí.
public record CuentaContableDto(long IdCuentaContable, string Codigo, string Nombre, string Tipo, string Naturaleza, bool Estado);
