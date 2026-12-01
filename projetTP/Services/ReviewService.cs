using Microsoft.Extensions.Options;

using MongoDB.Driver;
using projetTP.Models;

namespace projetTP.Services
{
    public class ReviewService
    {
        private readonly IMongoCollection<MovieReview> _reviewsCollection;

        public ReviewService(IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reviewsCollection = mongoDatabase.GetCollection<MovieReview>(mongoDbSettings.Value.CollectionName);
        }

        public async Task<List<MovieReview>> GetByMovieIdAsync(int movieId) =>
            await _reviewsCollection.Find(r => r.MovieId == movieId).ToListAsync();

        public async Task CreateAsync(MovieReview review) =>
            await _reviewsCollection.InsertOneAsync(review);

       public async Task<double> GetAverageRatingAsync(int movieId)
{
    var reviews = await GetByMovieIdAsync(movieId);
    
    if (reviews.Count == 0) 
        return 0.0;
        
    return reviews.Average(r => r.Rating);
}
    }
}