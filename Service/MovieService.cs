using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TP1.Models;
using TP1.Repositories;
using TP1.VM;

namespace TP1.Service;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _repo;
    public MovieService(IMovieRepository repo) => _repo = repo;

    public async Task<List<Movie>> ListByGenreAsync(Genre genre) => await _repo.GetByGenreAsync(genre);

    public async Task<List<Movie>> ListAvailableAsync(Genre genre, int pageNumber, int pageSize,
        Expression<Func<Movie, bool>> filter)
    {
        if (pageNumber < 0) pageNumber = 0;
        return await _repo.GetAvailablePagedAsync(genre, pageNumber, pageSize, filter);
    }

    public async Task<List<Movie>> ListByGenreIdAsync(int genreId) => await _repo.GetByGenreIdAsync(genreId);

    public async Task<List<Movie>> ListOrdreCroissantAsync() => await _repo.GetOrderedAsync();

    public async Task<List<MovieListItemVm>> GetMovieListAsync()
        => await _repo.Query().Include(m => m.Genre).Select(m => new MovieListItemVm
        {
            name = m.Name,
            genreName = m.Genre.Name,
            isAvailable = m.IsAvailable
        }).ToListAsync();

    public async Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable)
    {
        IQueryable<Movie> query = _repo.Query();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(k));
        }

        if (genreId.HasValue)
            query = query.Where(m => m.GenreId == genreId.Value);

        if (onlyAvailable)
            query = query.Where(m => m.IsAvailable);

        return await query.ToListAsync();
        
    }
    public async Task<int> CountAvailableAsync(Genre genre)
        => await _repo.Query().CountAsync(m => m.IsAvailable && m.GenreId == genre.Id);
}
    