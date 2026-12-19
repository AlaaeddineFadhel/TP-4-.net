using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace TP1.Repositories;

public class GenericRepository<T,TContext> : IGenericRepository<T,TContext> where T : class where TContext : DbContext
{
    private readonly TContext _context;
    private readonly DbSet<T> _set;
    public GenericRepository(TContext context)
    {
        _context = context;
        _set = context.Set<T>();
        
    }
    public TContext GetDBContext() => _context;
    
    
    public async Task<List<T>> GetAllAsync() => await _set.AsNoTracking().ToListAsync();

    public async  Task<T?> GetByIdAsync(int id) 
        // T is a generic type so we don't have in advance any information of its attributes => so EF core could import for any model its id (you must specify the type
        => await _set.AsNoTracking()
            .FirstOrDefaultAsync(t => EF.Property<int>(t, "Id") == id);
   

    public async Task<List<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        Expression<Func<T, object>>? navigationProperties = null)
    {
        IQueryable<T> query = _set.AsNoTracking();

        if (navigationProperties != null)
            query = query.Include(navigationProperties);

        return await query.Where(predicate).ToListAsync();
    }

    public  async Task  AddAsync(T entity) => await _set.AddAsync(entity);
    
    public void  Update(T entity) => _set.Update(entity);

    public void Delete(T entity)=> _set.Remove(entity);
    public async Task<int> SaveAsync() => await _context.SaveChangesAsync();
    public IQueryable<T> Query()
    => _set.AsNoTracking();
    public IQueryable<T> TrackedQuery()
        => _set;
}