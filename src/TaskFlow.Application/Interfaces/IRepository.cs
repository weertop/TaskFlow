using System.Linq.Expressions;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

/// <summary>
/// Repositorio generico: abstrae el acceso a datos para cualquier entidad.
/// Ventajas:
/// 1. DRY: No repetimos Find, Add, Update, Delete para cada entidad
/// 2. Testabilidad: Se mockea una sola interfaz para todas las entidades
/// 3. Consistencia: Todos los accesos a datos pasan por el mismo patron
/// 
/// NOTA: Algunos puristas de DDD prefieren repositorios especificos por agregado.
/// Aqui usamos generico por simplicidad educativa, pero es una decision consciente.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[] includes);
    Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object>>[] includes);
    Task<(List<T> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize,
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        params Expression<Func<T, object>>[] includes);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<int> CountAsync(Expression<Func<T, bool>>? filter = null);
}
