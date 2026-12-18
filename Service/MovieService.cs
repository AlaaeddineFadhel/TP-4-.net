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
    public async Task<Movie?> GetMovieAsync(int id) => await _repo.Query().Include(m => m.Genre).Where(m => m.Id == id).FirstOrDefaultAsync();
    public async Task<List<Movie>> ListByGenreAsync(Genre genre) => await _repo.GetByGenreAsync(genre);

    public async Task<List<Movie>> ListAvailableAsync(Genre genre, int pageNumber, int pageSize,
        Expression<Func<Movie, bool>> filter)
    {
        if (pageNumber < 0) pageNumber = 0;
        return await _repo.GetAvailablePagedAsync(genre, pageNumber, pageSize, filter);
    }
    public async Task<List<Movie>> GetMoviesPagedAsync(int pageNumber, int pageSize)
        => await _repo.Query().Include(m => m.Genre).Skip((pageNumber ) * pageSize).Take(pageSize).ToListAsync();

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

    public async  Task UpdateMovieAsync(Movie movie)
    {
        _repo.Update(movie);
        await  _repo.SaveAsync();
    }
    public async Task RemoveMovieAsync(Movie movie)
    {
        _repo.Delete(movie);
        await  _repo.SaveAsync();
    }

    public async  Task AddMovieAsync(Movie movie)
    {
        await _repo.AddAsync(movie);
        await _repo.SaveAsync();
    }
}
    