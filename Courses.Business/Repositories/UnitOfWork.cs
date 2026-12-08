using Courses.DataAccess;
using Courses.DataAccess.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace Courses.Business.Repositories;

public interface IUnitOfWork
{
    IGenericRepository<T> Repo<T>() where T : BaseEntity;
    Task<int> SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}

/// <summary>
/// Uses the same AppDbContext that Identity uses (one per web request),
/// so one transaction covers both. The DI container disposes the context.
/// </summary>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = [];

    public IGenericRepository<T> Repo<T>() where T : BaseEntity
    {
        if (!_repositories.TryGetValue(typeof(T), out var repository))
            _repositories[typeof(T)] = repository = new GenericRepository<T>(context);

        return (IGenericRepository<T>)repository;
    }

    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();

    public Task<IDbContextTransaction> BeginTransactionAsync() => context.Database.BeginTransactionAsync();
}
