using Microsoft.AspNetCore.Identity;

namespace projetTP.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string City { get; set; } = string.Empty;
        
        // Clé vers le Customer (sans contrainte de clé étrangère car dans une autre base)
        public int? CustomerId { get; set; }
    }
}