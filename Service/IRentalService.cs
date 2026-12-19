using TP1.Models;
using TP1.VM;

namespace TP1.Service;

public interface IRentalService
{
    public abstract Task add_rental(Movie movie);
    public Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
    public Task<List<FilmRentedCountVM>> GetMostRentedMoviesAsync(int top);
    public Task<List<Movie>> GetNeverRentedMoviesAsync();
    public Task<List<RentalHistoryVM>> GetRentalHistoryAsync(int customerId);
    

}