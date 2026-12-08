// Generado: tablas del módulo Clientes. Agrega aquí los DbSet de tu módulo; no toques los de otros.
namespace VentasSistema.Api.Compartido;

public partial class SistemaVentasDbContext
{
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<CategoriaCliente> CategoriasCliente => Set<CategoriaCliente>();
}
