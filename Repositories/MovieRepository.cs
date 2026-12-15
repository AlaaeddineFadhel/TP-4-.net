using Microsoft.EntityFrameworkCore;
using TP1.Data;
using TP1.Models;

namespace TP1.Repositories;

public class MovieRepository : GenericRepository<Movie,ApplicationDBContext>, IMovieRepository 
{

     public MovieRepository(ApplicationDBContext context) : base(context){}

     public Task<List<Movie>> GetAvailableAsync()  => FindAsync(mv => mv.IsAvailable);
     public Task<List<Movie>> GetByGenreAsync(Genre genre)
     => GetSet().AsNoTracking().Include(m => m.Genre).Where(mv => mv.Genre.Id == genre.Id).ToListAsync();
}