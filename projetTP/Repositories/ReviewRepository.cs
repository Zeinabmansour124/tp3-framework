using MongoDB.Driver;
using Microsoft.Extensions.Options;
using projetTP.Models;

namespace projetTP.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly IMongoCollection<MovieReview> _reviews;

        // L'erreur 5 venait probablement d'ici (il manquait public ou le nom était mal écrit)
        public ReviewRepository(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _reviews = database.GetCollection<MovieReview>(settings.Value.CollectionName);
        }

        public async Task<List<MovieReview>> GetByMovieIdAsync(int movieId)
        {
            return await _reviews.Find(r => r.MovieId == movieId).ToListAsync();
        }

        public async Task CreateAsync(MovieReview review)
        {
            await _reviews.InsertOneAsync(review);
        }

        public async Task<double> GetAverageRatingAsync(int movieId)
        {
            var reviews = await GetByMovieIdAsync(movieId);
            if (reviews.Count == 0) return 0.0;
            return reviews.Average(r => r.Rating);
        }
    }
}