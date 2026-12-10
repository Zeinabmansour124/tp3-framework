using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using projetTP.Models;
using projetTP.Services;
using projetTP.Repositories;
using Microsoft.EntityFrameworkCore;

namespace projetTP.Controllers
{
    [Authorize] // Nécessite d'être connecté
    public class RentalController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRentalRepository _rentalRepo;

        public RentalController(IRentalService rentalService, UserManager<ApplicationUser> userManager, IRentalRepository rentalRepo)
        {
            _rentalService = rentalService;
            _userManager = userManager;
            _rentalRepo = rentalRepo;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int movieId)
        {
            // 1. Récupérer l'utilisateur connecté
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.CustomerId == null) return Challenge();

            // 2. Appeler le service
            var result = await _rentalService.RentMovieAsync(user.CustomerId.Value, movieId);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            // 3. Rediriger vers la page du film
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }
         // Action pour afficher "Mes locations"
        public async Task<IActionResult> MesLocations()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.CustomerId == null) return Challenge();

            // On utilise le service de l'étape I.6
            var history = await _rentalService.GetRentalHistoryAsync(user.CustomerId.Value);
            return View(history);
        }

        // Q11 : Action Details sécurisée
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            
            // SÉCURITÉ : On cherche la location par son ID ET par l'ID du client connecté !
            var rental = await _rentalRepo.Query()
                .FirstOrDefaultAsync(r => r.Id == id && r.CustomerId == user.CustomerId);

            if (rental == null) 
                return NotFound(); // Si un pirate change l'ID dans l'URL, il tombe ici (404)

            return View(rental);
        }
    }
}