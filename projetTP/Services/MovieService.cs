using Microsoft.EntityFrameworkCore;
using projetTP.Models;
using projetTP.Repositories;
using projetTP.ViewModels;

namespace projetTP.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(Guid genreId)
        {
            return await _movieRepository.GetByGenreAsync(genreId);
        }

        public async Task<IEnumerable<Movie>> GetAllMoviesSortedAsync()
        {
            return await _movieRepository.Query()
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Genre!.Name)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<MovieListItemVm>> GetMovieListAsync()
        {
            return await _movieRepository.Query()
                .Select(m => new MovieListItemVm
                {
                    Name = m.Name,
                    GenreName = m.Genre!.Name,
                    IsAvailable = m.IsAvailable
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GetMovieCountByGenreAsync()
        {
            return await _movieRepository.Query()
                .GroupBy(m => m.Genre!.Name)
                .Select(g => new 
                {
                    GenreName = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
        {
            var query = _movieRepository.Query().Include(m => m.Genre).AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(m => m.Name.ToLower().Contains(keyword.ToLower()));
            }

            if (genreId.HasValue)
            {
                query = query.Where(m => m.GenreId == genreId.Value);
            }

            if (onlyAvailable)
            {
                query = query.Where(m => m.IsAvailable);
            }

            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<bool> CanDeleteGenreAsync(Guid genreId)
        {
            return !await _movieRepository.Query().AnyAsync(m => m.GenreId == genreId);
        }
        public async Task<IEnumerable<Movie>> GetAvailableMoviesPagedAsync(Guid genreId, int page, int pageSize)
{
    var query = _movieRepository.Query()
        .Where(m => m.GenreId == genreId && m.IsAvailable)
        .OrderBy(m => m.Name)
        .Skip((page - 1) * pageSize) 
        .Take(pageSize);             
    return await query.AsNoTracking().ToListAsync();
}
    }
}