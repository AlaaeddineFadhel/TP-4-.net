using Microsoft.EntityFrameworkCore;
using TP1.Data;
using TP1.Models;

namespace TP1.Service;

public class RentalService
{
    public readonly ApplicationDBContext _db1;
    public readonly RentalDBContext _db2;
    public RentalService(ApplicationDBContext db1, RentalDBContext db2)
    {
        _db1 = db1;
        _db2 = db2;
        
    }
    public async Task add_rental(Movie movie)
    {
        await using var transaction =
            await _db1.Database.BeginTransactionAsync();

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
            _db1.Update(movie);
            _db2.Rentals.Add(rental);

            // 5. Save both contexts
            await _db1.SaveChangesAsync();
            await _db2.SaveChangesAsync();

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