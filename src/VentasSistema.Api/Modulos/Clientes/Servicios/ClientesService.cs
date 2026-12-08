using System.Linq.Expressions;
using VentasSistema.Api.Modulos.Clientes.Dtos;

namespace VentasSistema.Api.Modulos.Clientes.Servicios;

public class ClientesService(SistemaVentasDbContext db) : IClientesService
{
    private static readonly Expression<Func<Cliente, ClienteDto>> ADto = x => new ClienteDto(
        x.IdCliente, x.Persona.NumeroIdentificacion, x.Persona.NombresRazonSocial, x.Persona.Apellidos, x.CategoriaCliente.NombreCategoria, x.LimiteCredito, x.Persona.Activo);

    public Task<List<ClienteDto>> ListarAsync() =>
        db.Clientes
            .OrderBy(x => x.Persona.NombresRazonSocial)
            .Select(ADto)
            .ToListAsync();

    public Task<ClienteDto?> ObtenerAsync(long id) =>
        db.Clientes.Where(x => x.IdCliente == id).Select(ADto).FirstOrDefaultAsync();

    public Task<decimal> ObtenerDescuentoBaseAsync(long idCliente) =>
        throw new NotImplementedException("CU-CLI-05: pendiente del grupo de Clientes.");

    public Task<long> RegistrarPersonaAsync(Persona persona) =>
        throw new NotImplementedException("CU-CLI-01: pendiente del grupo de Clientes.");
}
