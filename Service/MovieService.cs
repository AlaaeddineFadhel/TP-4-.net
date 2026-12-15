using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TP1.Models;
using TP1.Repositories;

namespace TP1.Service;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _repo;
    public MovieService(IMovieRepository repo)
    {
        _repo = repo;
    }
    public async Task<List<Movie>> ListByGenreAsync(Genre genre)
    =>await _repo.GetByGenreAsync(genre);

    public Task<List<Movie>> ListAvailableMovieIdAsync(Genre genre, int pageNumber, int pageSize, Expression<Func<Movie, bool>> filter)
    => _repo.GetSet().Include(mv=>mv.Genre).Where(mv=>mv.IsAvailable).Where(mv=>mv.Genre ==genre).Where(filter).Skip((pageNumber - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();

    public async Task<List<Movie>> ListByGenreIdAsync(int genreId) => await _repo.GetSet().Where(mv => mv.GenreId == genreId).AsNoTracking().ToListAsync();

    public  async Task<List<Movie>> ListOrdreCroissantAsync() =>await  _repo.GetSet()
        .Include(m => m.Genre)
        .OrderBy(mv => mv.Name).ThenBy(mv=>mv.Genre.Name)
        .AsNoTracking().ToListAsync();


}