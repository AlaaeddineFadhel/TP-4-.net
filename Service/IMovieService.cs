using System.Linq.Expressions;
using TP1.Models;

namespace TP1.Service;

public interface IMovieService
{
    public  Task<List<Movie>> ListByGenreAsync(Genre genre);
    public  Task<List<Movie>> ListOrdreCroissantAsync();
    public Task<List<Movie>> ListByGenreIdAsync(int genreId);
    public  Task<List<Movie>> ListAvailableMovieIdAsync(Genre genre,int pageNumber, int pageSize,Expression<Func<Movie,bool>> predicate);
    
}