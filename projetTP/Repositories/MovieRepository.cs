using Microsoft.EntityFrameworkCore;
using projetTP.Models;

namespace projetTP.Repositories
{
public class MovieRepository : GenericRepository<Movie ,ApplicationDbContext>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext context) : base(context){}
    public async Task<IEnumerable<Movie>> GetByGenreAsync(Guid genreId)
    {
        return await _dbSet.Where(m => m.GenreId == genreId).ToListAsync();
    }
    public async Task<IEnumerable<Movie>> GetAvailableAsync()
    {
        return await _dbSet.Include(m => m.Genre).
                           Where(m => m.IsAvailable)
                           .ToListAsync();
    }
            
}

    // Implement additional methods specific to Movie repository here
}


