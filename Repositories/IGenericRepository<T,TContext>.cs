using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace TP1.Repositories;

public interface IGenericRepository<T,TContext> where T  : class where TContext : DbContext
{
    public IQueryable<T> Query();
    public abstract TContext GetDBContext();
    public abstract Task<List<T>> GetAllAsync();
    public abstract Task<T?> GetByIdAsync(int id);
    public abstract Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate,Expression<Func<T, object>>? navigationProperties = null);
    public abstract Task AddAsync(T entity);
    public abstract void Update(T entity);
    public abstract void Delete(T entity);
    public abstract Task<int> SaveAsync();
    public IQueryable<T> TrackedQuery();
}