using projetTP.Models;
using projetTP.ViewModels;

namespace projetTP.Services
{
    public interface IMovieService
    {
        
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(Guid genreId);
        Task<IEnumerable<Movie>> GetAllMoviesSortedAsync();
        
        Task<IEnumerable<MovieListItemVm>> GetMovieListAsync();
        Task<IEnumerable<object>> GetMovieCountByGenreAsync(); // On utilisera un objet anonyme pour le regroupement
        Task<IEnumerable<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
        Task<bool> CanDeleteGenreAsync(Guid genreId);
    }
}