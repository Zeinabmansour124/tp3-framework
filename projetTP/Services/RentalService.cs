using projetTP.Repositories;
using projetTP.ViewModels;
using projetTP.Models;
using Microsoft.EntityFrameworkCore;

namespace projetTP.Services
{
    public class RentalService : IRentalService
    {
        private readonly ApplicationDbContext _catalogDb;
        private readonly RentalDbContext _rentalDb;

        // On injecte les deux bases !
        public RentalService(ApplicationDbContext catalogDb, RentalDbContext rentalDb)
        {
            _catalogDb = catalogDb;
            _rentalDb = rentalDb;
        }

        
        private readonly IRentalRepository _rentalRepo;
        private readonly IMovieRepository _movieRepo;

        public RentalService(IRentalRepository rentalRepo, IMovieRepository movieRepo)
        {
            _rentalRepo = rentalRepo;
            _movieRepo = movieRepo;
        }
        public async Task<(bool Success, string Message)> RentMovieAsync(int customerId, int movieId)
{
    // 1. Vérifier si le film existe et est disponible
    var movie = await _movieRepo.GetByIdAsync(movieId);
    if (movie == null) return (false, "Film introuvable.");
    if (!movie.IsAvailable) return (false, "Ce film est déjà loué.");

    // 2. Marquer le film comme indisponible (Base Catalogue)
    movie.IsAvailable = false;
    _movieRepo.Update(movie);
    
    // 3. Créer la location (Base Location)
    var rental = new Rental
    {
        MovieId = movieId,
        CustomerId = customerId,
        RentedAt = DateTime.Now
    };

    try
    {
        // ICI : Si on utilise [ConcurrencyCheck], la sauvegarde du film peut échouer
        await _movieRepo.SaveChangesAsync(); // On sauvegarde le film d'abord
        
        await _rentalRepo.AddAsync(rental);
        await _rentalRepo.SaveChangesAsync();
        
        return (true, "Film loué avec succès !");
    }
    catch (DbUpdateConcurrencyException)
    {
        // Q10 : Quelqu'un a loué le film entre temps
        return (false, "Désolé, ce film vient d'être loué par quelqu'un d'autre.");
    }
}

        public async Task<IEnumerable<RentalHistoryVm>> GetRentalHistoryAsync(int customerId)
        {
            var rentals = await _rentalRepo.GetByCustomerIdAsync(customerId);

            var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();

            var movies = await _movieRepo.FindAsync(m => movieIds.Contains(m.Id));
            var movieDict = movies.ToDictionary(m => m.Id, m => m.Name);

            return rentals.Select(r => new RentalHistoryVm
            {
                MovieName = movieDict.ContainsKey(r.MovieId) ? movieDict[r.MovieId] : "Film inconnu",
                RentedAt = r.RentedAt
            }).ToList();
        }
        
    }
}