using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using projetTP.Models;

namespace projetTP.Controllers
{
    [Route("Customer")]
    public class CustomerController : Controller
    {
        private readonly RentalDbContext _db;

        public CustomerController(RentalDbContext db)
        {
            _db = db;
        }

        // --- INDEX ---
        public async Task<IActionResult> Index()
        {
            // Utilisation de Include pour charger l'abonnement
            var customers = await _db.Customers
                .AsNoTracking()
                .Include(c => c.MembershipType)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(customers);
        }
    [HttpGet("Create")]

        // --- CREATE GET ---
        public IActionResult Create()
        {
            LoadMemberships();
            return View();
        }

        // --- CREATE POST ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                // Le code du TP pour extraire les erreurs
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                LoadMemberships();
                return View(c);
            }
            
            _db.Customers.Add(c);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // --- MÉTHODE UTILITAIRE ---
        private void LoadMemberships()
        {
            ViewBag.Memberships = _db.MembershipTypes
                .AsNoTracking()
                .Select(m => new SelectListItem
                {
                    Text = m.Name,
                    Value = m.Id.ToString()
                })
                .ToList();
        }
    }
}