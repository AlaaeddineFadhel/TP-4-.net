using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TP1.Models;
using TP1.Repositories;

namespace TP1.Service;
public class MovieService : IMovieService
{
    private readonly IMovieRepository _repo;
    public MovieService(IMovieRepository repo) => _repo = repo;

    public Task<List<Movie>> ListByGenreAsync(Genre genre) => _repo.GetByGenreAsync(genre);

    public Task<List<Movie>> ListAvailableAsync(Genre genre, int pageNumber, int pageSize,
        Expression<Func<Movie, bool>> filter)
    {
        if (pageNumber < 1) pageNumber = 1;
        return _repo.GetAvailablePagedAsync(genre, pageNumber, pageSize, filter);
    }

    public Task<List<Movie>> ListByGenreIdAsync(int genreId) => _repo.GetByGenreIdAsync(genreId);

    public Task<List<Movie>> ListOrdreCroissantAsync() => _repo.GetOrderedAsync();
}