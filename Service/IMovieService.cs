using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TP1.Models;
using TP1.VM;

namespace TP1.Service;

public interface IMovieService
{
    public Task<Movie?> GetMovieAsync(int id);
    public  Task<List<Movie>> ListByGenreAsync(Genre genre);
    public  Task<List<Movie>> ListOrdreCroissantAsync();
    public Task<List<Movie>> ListByGenreIdAsync(int genreId);
    public  Task<List<Movie>> ListAvailableAsync(Genre genre,int pageNumber, int pageSize,Expression<Func<Movie,bool>> predicate);
    public Task<List<MovieListItemVm>> GetMovieListAsync();
    public Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable);
    public  Task<int> CountAvailableAsync(Genre genre);
    public  Task<List<Movie>> GetMoviesPagedAsync(int pageNumber, int pageSize);
    public Task UpdateMovieAsync(Movie movie);
    public Task AddMovieAsync(Movie movie);
    public Task RemoveMovieAsync(Movie movie);

}