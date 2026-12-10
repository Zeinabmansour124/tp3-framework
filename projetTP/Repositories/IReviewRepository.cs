using projetTP.Models;

namespace projetTP.Repositories
{
    public interface IReviewRepository
    {
        // On ajoute "Async" à la fin du nom
        Task<List<MovieReview>> GetByMovieIdAsync(int movieId); 
        Task CreateAsync(MovieReview review);
        Task<double> GetAverageRatingAsync(int movieId);
    }
}