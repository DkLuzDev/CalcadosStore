using System.Linq.Expressions;

namespace CalcadosStore.Domain.Interfaces;

/// <summary>
/// Generic repository over any entity type. Keeping data-access behind this interface
/// means the Application layer never references EF Core directly, so swapping the ORM
/// or adding caching later doesn't ripple through the whole codebase.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> Query();
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}
