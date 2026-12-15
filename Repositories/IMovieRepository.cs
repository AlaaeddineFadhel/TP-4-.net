using TP1.Data;
using TP1.Models;

namespace TP1.Repositories;

public interface IMovieRepository : IGenericRepository<Movie,ApplicationDBContext>
{
    public abstract Task<List<Movie>> GetByGenreAsync(int id);
    public abstract Task<List<Movie>> GetAvailableAsync();
    


}