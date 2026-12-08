namespace VentasSistema.Api.Compartido;

/// <summary>
/// Contexto único sobre la base existente <c>sistema_ventas</c> (database-first: no hay migraciones).
/// Es partial: cada módulo declara sus DbSet en Modulos/&lt;Módulo&gt;/Datos/&lt;Módulo&gt;DbSets.cs.
/// Al ser scoped, todos los servicios de una petición comparten la misma conexión y transacción.
/// </summary>
public partial class SistemaVentasDbContext(DbContextOptions<SistemaVentasDbContext> options) : DbContext(options)
{
    public DbSet<AuditoriaEspejo> AuditoriasEspejo => Set<AuditoriaEspejo>();
    public DbSet<ImportacionPendiente> ImportacionesPendientes => Set<ImportacionPendiente>();
}
