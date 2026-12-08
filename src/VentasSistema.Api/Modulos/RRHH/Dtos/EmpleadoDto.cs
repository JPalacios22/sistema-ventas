namespace VentasSistema.Api.Modulos.RRHH.Dtos;

public record EmpleadoDto(long IdEmpleado, string CodigoEmpleado, string Nombres, string? Apellidos, string Cargo, string Departamento, string Estado);
