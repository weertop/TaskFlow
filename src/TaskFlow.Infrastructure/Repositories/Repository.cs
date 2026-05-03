using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Repositories;

/// <summary>
/// Implementacion generica del patron Repository.
/// 
/// VENTAJAS:
/// - Abstrae EF Core: si cambiamos a Dapper o Mongo, solo se modifica esta clase
/// - DRY: operaciones CRUD definidas una vez para todas las entidades
/// - Testable: facil de mockear (solo IRepository<T>)
/// 
/// LIMITACIONES CONOCIDAS:
/// - El repositorio generico puede llevar a consultas ineficientes si no se
///   especifican bien los Includes (N+1 queries).
/// - Para queries muy complejas, considerar un patron CQRS con MediatR.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _dbSet;

        // Include permite cargar entidades relacionadas en una sola consulta (eager loading)
        // Sin esto, acceder a una propiedad de navegacion haria otra consulta a BD (N+1)
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // FindAsync busca por clave primaria, usa cache de primer nivel de EF
        // Pero no soporta Includes, por eso usamos FirstOrDefault con el ID
        return await query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
    }

    public async Task<List<T>> GetAllAsync(
        Expression<Func<T, bool>>? filter = null,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _dbSet;

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        if (filter != null)
        {
            query = query.Where(filter);
        }

        return await query.ToListAsync();
    }

    public async Task<(List<T> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize,
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _dbSet;

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        if (filter != null)
        {
            query = query.Where(filter);
        }

        // Contar antes de paginar: EF Core lo traduce a SELECT COUNT(*)
        // Se hace sobre la misma query filtrada (sin paginacion)
        var totalCount = await query.CountAsync();

        if (orderBy != null)
        {
            query = orderBy(query);
        }

        // Skip/Take se traducen a OFFSET/FETCH en SQL Server
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>>? filter = null)
    {
        IQueryable<T> query = _dbSet;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        return await query.CountAsync();
    }
}
