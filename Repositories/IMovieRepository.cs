using System.Linq.Expressions;
using TP1.Data;
using TP1.Models;

namespace TP1.Repositories;

public interface IMovieRepository : IGenericRepository<Movie,ApplicationDBContext>
{
    public abstract Task<List<Movie>> GetByGenreAsync(Genre genre);
    public abstract Task<List<Movie>> GetAvailableAsync();
    public Task<List<Movie>> GetAvailablePagedAsync(Genre genre, int pageNumber, int pageSize, Expression<Func<Movie, bool>> filter);
    public Task<List<Movie>> GetByGenreIdAsync(int genreId);
    public Task<List<Movie>> GetOrderedAsync();
    


}