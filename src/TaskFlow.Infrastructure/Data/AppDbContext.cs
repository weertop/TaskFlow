using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Data;

/// <summary>
/// DbContext: punto de entrada a la base de datos.
/// 
/// RESPONSABILIDADES:
/// - Configurar el modelo (aplicando IEntityTypeConfiguration)
/// - Exponer DbSets para cada entidad
/// - Ejecutar seed data al crearse la BD
/// 
/// PATRONES:
/// - Unit of Work: DbContext actua como UoW, trackeando cambios y aplicandolos en SaveChanges
/// - Fluent API: configuraciones en clases separadas (no en OnModelCreating gigante)
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar todas las configuraciones Fluent API del assembly actual
        // Esto evita un OnModelCreating de 500 lineas
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Seed data se maneja via migraciones EF Core (InitialCreate.cs)
        // o via scripts SQL independientes en database/sql/
        // Esto mantiene la separacion entre esquema y datos
    }
}
