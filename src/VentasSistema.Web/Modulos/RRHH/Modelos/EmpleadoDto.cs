namespace VentasSistema.Web.Modulos.RRHH.Modelos;

// Copia de EmpleadoDto de la API (src/VentasSistema.Api/Modulos/RRHH/Dtos). Si cambia allá, cámbialo aquí.
public record EmpleadoDto(long IdEmpleado, string CodigoEmpleado, string Nombres, string? Apellidos, string Cargo, string Departamento, string Estado);
