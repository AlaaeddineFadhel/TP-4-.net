
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TP1.Data;
using TP1.Models;
using TP1.Repositories;
using TP1.VM;

namespace TP1.Service;

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre, ApplicationDBContext> _repo;
    public GenreService(IGenericRepository<Genre, ApplicationDBContext> repo)
    { 
        _repo = repo;
    }

    public async Task<Genre?> GetGenreAsync(int genreId)
        => await _repo.GetByIdAsync(genreId);

    public async Task<List<Genre>> GetAllGenresAsync() => await _repo.GetAllAsync();

    public async Task AddGenreAsync(Genre genre)
    {
        await _repo.AddAsync(genre);
        await _repo.SaveAsync();
    }

    public async Task<List<GenreCountVM>> GetMovieCountByGenreAsync()
        => await _repo.Query().Include(m=>m.Movies)
            .SelectMany(g => g.Movies.DefaultIfEmpty(), (g, m) => new { Genre = g, Movie = m })
            .GroupBy(x => x.Genre)
            .Select(grp => new GenreCountVM
            {
                genre = grp.Key,                             
                number = grp.Count(x => x.Movie != null)      
            })
            .OrderByDescending(x => x.number)
            .ToListAsync();

    public async Task<bool> CanDeleteGenreAsync(int genreId)
        => await _repo.Query().AnyAsync(g => g.Id == genreId && !g.Movies.Any());
    
}