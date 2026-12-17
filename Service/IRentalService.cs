using TP1.Models;

namespace TP1.Service;

public interface IRentalService
{
    public abstract Task add_rental(Movie movie);
    public Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
}