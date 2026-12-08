using System.Linq.Expressions;
using Courses.DataAccess;
using Courses.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    /// <summary>A query that has not run yet, so filters are executed by SQL Server.</summary>
    IQueryable<T> Query();
    Task<T?> GetByIdAsync(int id);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    void Add(T entity);
    void AddRange(IEnumerable<T> entities);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
}

public class GenericRepository<T>(AppDbContext context) : IGenericRepository<T> where T : BaseEntity
{
    private readonly DbSet<T> _set = context.Set<T>();

    public IQueryable<T> Query() => _set;
    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => _set.AnyAsync(predicate);
    public void Add(T entity) => _set.Add(entity);
    public void AddRange(IEnumerable<T> entities) => _set.AddRange(entities);
    public void Remove(T entity) => _set.Remove(entity);
    public void RemoveRange(IEnumerable<T> entities) => _set.RemoveRange(entities);
}
