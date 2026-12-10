using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using projetTP.Models; // Assure-toi que c'est le bon namespace
using projetTP.Services; // Assure-toi que c'est le bon namespace
using Microsoft.AspNetCore.Authorization;
namespace projetTP.Controllers
{
    [Route("Movie")]
    [Authorize(Roles = "Admin")]
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly RentalDbContext _rentalContext;
        private readonly ReviewService _reviewService;
        public MovieController(ApplicationDbContext context, RentalDbContext rentalContext, ReviewService reviewService)
        {
            _context = context;
            _rentalContext = rentalContext;
            _reviewService = reviewService;
        }

        // GET: /Movie ou /Movie/Index
        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index(string sortOrder, string searchString, int? pageNumber, int pageSize = 5)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["GenreSortParm"] = sortOrder == "genre" ? "genre_desc" : "genre";

            var movies = _context.Movies.Include(m => m.Genre).AsNoTracking();

            switch (sortOrder)
            {
                case "name_desc":
                    movies = movies.OrderByDescending(m => m.Name);
                    break;
                case "genre":
                    movies = movies.OrderBy(m => m.Genre.Name);
                    break;
                case "genre_desc":
                    movies = movies.OrderByDescending(m => m.Genre.Name);
                    break;
                default:
                    movies = movies.OrderBy(m => m.Name);
                    break;
            }

            int pageIndex = pageNumber ?? 1;
            // Assure-toi d'avoir la classe PaginatedList dans tes Models
            return View(await PaginatedList<Movie>.CreateAsync(movies, pageIndex, pageSize));
        }

        // GET: /Movie/released/2020/03
        [HttpGet("released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year = 2020, int month = 1)
        {
            return Content($"Year: {year}, Month: {month}");
        }

        // ==========================================
        // CREATE (GET) - Afficher le formulaire
        // ==========================================
        [HttpGet("Create")] // <-- Ajout de la route explicite
        public IActionResult Create()
        {
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name");
            return View();
        }

        // ==========================================
        // CREATE (POST) - Enregistrer le film
        // ==========================================
        [HttpPost("Create")] // <-- Ajout de la route explicite pour le POST
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            movie.IsAvailable = true;

            if (ModelState.IsValid)
            {
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        // ==========================================
        // DETAILS (GET) - Afficher un film
        // ==========================================
        [HttpGet("Details/{id:int}")] // <-- Ajout de {id:int} pour que l'URL soit /Movie/Details/1
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            ViewBag.Customers = new SelectList(await _rentalContext.Customers.ToListAsync(), "Id", "Name");
            var reviews = await _reviewService.GetByMovieIdAsync(id);
            var averageRating = await _reviewService.GetAverageRatingAsync(id);
            var viewModel = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = reviews,
                AverageRating = averageRating
            };
            return View(viewModel);
        }

        // ==========================================
        // EDIT (GET) - Afficher le formulaire de modification
        // ==========================================
        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        // ==========================================
        // EDIT (POST) - Enregistrer les modifications
        // ==========================================
        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
        {
            if (id != movie.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        // ==========================================
        // DELETE (GET) - Confirmer la suppression
        // ==========================================
        [HttpGet("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // ==========================================
        // DELETE (POST) - Supprimer le film
        // ==========================================
        [HttpPost("Delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null) _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AddReview(MovieReview review)
{
    if (ModelState.IsValid)
    {
        review.CreatedAt = DateTime.UtcNow;
        await _reviewService.CreateAsync(review);
    }
    return RedirectToAction(nameof(Details), new { id = review.MovieId });
}
    }
}