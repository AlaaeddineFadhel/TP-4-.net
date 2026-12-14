using Microsoft.EntityFrameworkCore;
using TP1.Data;
using TP1.Models;
using TP1.Repositories;

namespace TP1.Service;

public class RentalService : IRentalService
{
    private readonly IGenericRepository<Rental,RentalDBContext> _rentals;
    private readonly IGenericRepository<Movie,ApplicationDBContext> _movies;
    
    
    public RentalService(IGenericRepository<Rental,RentalDBContext> rentals, IGenericRepository<Movie,ApplicationDBContext> movies)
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