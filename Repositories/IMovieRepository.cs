using TP1.Data;
using TP1.Models;

namespace TP1.Repositories;

public interface IMovieRepository : IGenericRepository<Movie,ApplicationDBContext>
{
    public abstract Task<List<Movie>> GetByGenreAsync(Genre genre);
    public abstract Task<List<Movie>> GetAvailableAsync();
    


}