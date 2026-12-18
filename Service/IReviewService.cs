using TP1.Models;

namespace TP1.Service;

public interface IReviewService
{
    public Task AddReviewAsync(Review review);
    public Task<List<Review>> GetByMovieIdAsync(int movieId);
}