using TP1.Models;
using TP1.Repositories;

namespace TP1.Service;

public class ReviewService : IReviewService
{
    private readonly IGenericRepository<Review,ReviewDBContext> _repo;

    public ReviewService(IGenericRepository<Review, ReviewDBContext> repo)
    {
        _repo = repo;
    }

    public async Task AddReviewAsync(Review review)
    {
        await _repo.AddAsync(review);
        await _repo.SaveAsync();

    }

    public Task<List<Review>> GetByMovieIdAsync(int movieId)
    => _repo.FindAsync(r => r.MovieId == movieId); 
}