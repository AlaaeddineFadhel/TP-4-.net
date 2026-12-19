using Microsoft.EntityFrameworkCore;

using TP1.Models;
using TP1.Repositories;
using TP1.VM;

namespace TP1.Service;

public class RentalService : IRentalService
{
    private readonly IGenericRepository<Rental,RentalDBContext> _rentals;
    private readonly IMovieRepository _movies;
    
    
    public RentalService(IGenericRepository<Rental,RentalDBContext> rentals, IMovieRepository movies)
    {
        
        _rentals = rentals;
        _movies= movies;
        
    }

    public async Task<Rental> add_rental(Movie movie, Customer customer)
    {
        await using var transaction =
            await _movies.GetDBContext().Database.BeginTransactionAsync();

        try
        {
            // 1. Retrieve the movie
            Rental rental = new Rental
            {
                MovieId = movie.Id,
                RentedAt = DateTime.UtcNow,
                CustomerId = customer.Id
            };


            // 2. Check availability
            if (!movie.IsAvailable)
                throw new Exception("Movie is not available.");

            // 3. Update movie
            movie.IsAvailable = false;

            // 4. Create rental
            rental.RentedAt = DateTime.UtcNow;
            _movies.Update(movie);
            await _rentals.AddAsync(rental);

            // 5. Save both contexts
            await _movies.SaveAsync();
            await _rentals.SaveAsync();

            // 6. Commit transaction
            await transaction.CommitAsync();
            return rental;
        }
        
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }




    public async Task<List<Rental>> GetLastRentalsAsync(int customerId, int n)
        => await _rentals.Query().Where(r => r.CustomerId == customerId).OrderByDescending(r => r.RentedAt).Take(n).ToListAsync();

    public async Task<List<FilmRentedCountVM>> GetMostRentedMoviesAsync(int top)
    {
        // 1. Group, count, sort, and limit in SQL
        var counts = await _rentals.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.MovieId)          // deterministic order on ties
            .Take(top)
            .ToListAsync();

        // 2. Load only the needed movies in one query
        var ids = counts.Select(c => c.MovieId).ToList();
        var movies = await _movies.Query()
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id);

        // 3. Combine in memory
        return counts.Select(c => new FilmRentedCountVM
        {
            movie = movies[c.MovieId],
            filmCount = c.Count
        }).ToList();
    }

    public async  Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        List<int> ids = await _rentals.Query().GroupBy(m => m.MovieId).Select(g => g.Key).ToListAsync();
        return await _movies.Query().Except(_movies.Query().Where(m => ids.Contains(m.Id))).ToListAsync();

    }

    public async Task<List<RentalHistoryVM>> GetRentalHistoryAsync(int customerId)
    {
        var rentals = await _rentals.FindAsync(r => r.CustomerId == customerId);

        var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();

        var movies = await _movies.Query()
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return rentals.Select(r => new RentalHistoryVM
        {
            location= r,       
            rentedAt = r.RentedAt,
            title = movies.TryGetValue(r.MovieId, out var name) ? name : "Unknown"
        }).ToList();
    }

    public async Task<Rental?> GetRentalAsync(int id)
    {
        return await _rentals.GetByIdAsync(id);
    }
}
