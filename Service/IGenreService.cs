using TP1.Models;
using TP1.VM;

namespace TP1.Service;
public interface IGenreService
{
    public abstract Task<List<Genre>> GetAllGenresAsync();
    public abstract Task<List<GenreCountVM>> GetMovieCountByGenreAsync();
    public Task AddGenreAsync(Genre genre);
    public Task<bool> CanDeleteGenreAsync(int genreId);
    public Task<Genre?> GetGenreAsync(int genreId);
}