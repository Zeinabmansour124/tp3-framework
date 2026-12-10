using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using projetTP.Models;
using projetTP.Services;

namespace projetTP.Controllers
{
    [Authorize] // Nécessite d'être connecté
    public class RentalController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalController(IRentalService rentalService, UserManager<ApplicationUser> userManager)
        {
            _rentalService = rentalService;
            _userManager = userManager;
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
    }
}