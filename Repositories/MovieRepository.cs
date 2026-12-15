using Microsoft.EntityFrameworkCore;
using TP1.Data;
using TP1.Models;

namespace TP1.Repositories;

public class MovieRepository : GenericRepository<Movie,ApplicationDBContext>, IMovieRepository 
{

     public MovieRepository(ApplicationDBContext context) : base(context){}

     public Task<List<Movie>> GetAvailableAsync()  => 
         GetSet()
         .AsNoTracking()
         .Where(mv =>mv.IsAvailable == true)
         .ToListAsync();
     public Task<List<Movie>> GetByGenreAsync(int id)
     => GetSet().AsNoTracking().Include(m => m.Genre).Where(mv => mv.Genre.Id == id).ToListAsync();
}