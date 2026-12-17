using TP1.VM;

namespace TP1.Service;
public interface IGenreService
{
    public abstract Task<List<GenreCountVM>> GetMovieCountByGenreAsync();
}