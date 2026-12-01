using projetTP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace projetTP.Services
{
public class RentalService
    
    {
        private readonly ApplicationDbContext _catalogDb;
        private readonly RentalDbContext _rentalDb;

        // On injecte les deux bases !
        public RentalService(ApplicationDbContext catalogDb, RentalDbContext rentalDb)
        {
            _catalogDb = catalogDb;
            _rentalDb = rentalDb;
        }

        // Retourne un tuple : (bool Success, string Message)
        public async Task<(bool Success, string Message)> RentMovieAsync(int movieId, int customerId)
        {
            // 1. Vérifier si le film existe et est disponible
            var movie = await _catalogDb.Movies.FindAsync(movieId);
            if (movie == null) return (false, "Film introuvable.");
            if (!movie.IsAvailable) return (false, "Ce film est déjà loué.");

            // 2. Vérifier si le client existe
            var customer = await _rentalDb.Customers.FindAsync(customerId);
            if (customer == null) return (false, "Client introuvable.");

            // 3. Opération 1 : Mettre à jour le catalogue
            movie.IsAvailable = false;
            await _catalogDb.SaveChangesAsync();

            // 4. Opération 2 : Créer la location
            try
            {
                var rental = new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.UtcNow
                };
                _rentalDb.Rentals.Add(rental);
                await _rentalDb.SaveChangesAsync();
            }
            catch (Exception)
            {
                // COMPENSATION : Si la location échoue, on remet le film en disponible !
                movie.IsAvailable = true;
                await _catalogDb.SaveChangesAsync();
                return (false, "Erreur lors de la location. L'opération a été annulée.");
            }

            return (true, "Film loué avec succès !");
        }
    }
}