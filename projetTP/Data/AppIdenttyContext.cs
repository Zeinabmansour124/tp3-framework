using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // <-- C'est LUI qui manque !
using Microsoft.EntityFrameworkCore;
using projetTP.Models;

namespace projetTP.Data
{
    public class AppIdentityDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
        {
        }
    }
}