using Microsoft.EntityFrameworkCore;
using TP1.Data;
using TP1.Models;
using TP1.Repositories;

namespace TP1.Service;

public class RentalService
{
    private readonly IGenericRepository<Rental> _rentals;
    private readonly IGenericRepository<Movie> _movies;
    
    private readonly ApplicationDBContext _db1;
    private readonly RentalDBContext _db2;
    public RentalService(IGenericRepository<Rental> rentals, IGenericRepository<Movie> movies)
    {
        _rentals = rentals;
        _movies= movies;
        
    }
    public async Task add_rental(Movie movie)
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
            };
            

            // 2. Check availability
            if (!movie.IsAvailable)
                throw new Exception("Movie is not available.");

            // 3. Update movie
            movie.IsAvailable = false;

            // 4. Create rental
            rental.RentedAt = DateTime.UtcNow;
            await _movies.AddAsync(movie);
            await _rentals.AddAsync(rental);

            // 5. Save both contexts
            await _movies.SaveAsync();
            await _rentals.SaveAsync();

            // 6. Commit transaction
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}