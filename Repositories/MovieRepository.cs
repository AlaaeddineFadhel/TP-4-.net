using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TP1.Data;
using TP1.Models;

namespace TP1.Repositories;

public class MovieRepository : GenericRepository<Movie, ApplicationDBContext>, IMovieRepository
{

     public MovieRepository(ApplicationDBContext context) : base(context)
     {
     }

     public async Task<List<Movie>> GetAvailableAsync() => await FindAsync(mv => mv.IsAvailable);

     public async Task<List<Movie>> GetByGenreAsync(Genre genre)
          => await Query().Include(m => m.Genre).Where(mv => mv.Genre.Id == genre.Id).ToListAsync();
     
     public async Task<List<Movie>> GetAvailablePagedAsync(
          Genre genre, int pageNumber, int pageSize, Expression<Func<Movie, bool>> filter)
     {
          var query = Query()
               .Include(m => m.Genre)
               .Where(m => m.IsAvailable && m.GenreId == genre.Id)
               .Where(filter)
               .OrderBy(m => m.Name)
               .Skip((pageNumber) * pageSize)
               .Take(pageSize);
          Console.WriteLine("====================== SQL PAGINATION =========================");
          Console.WriteLine(query.ToQueryString());
          return await query.ToListAsync();
          

     }
     
     public async Task<List<Movie>> GetByGenreIdAsync(int genreId)
          => await Query().AsNoTracking().Where(m => m.GenreId == genreId).ToListAsync();

     public async Task<List<Movie>> GetOrderedAsync()
          => await Query()
               .Include(m => m.Genre)
               .OrderBy(m => m.Name).ThenBy(m => m.Genre.Name)
               .ToListAsync();

}