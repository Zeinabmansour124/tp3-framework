using Microsoft.EntityFrameworkCore;
using projetTP.Models;
using System.Text.Json;
using System.IO;
using System;
using Microting.EntityFrameworkCore.MySql.Infrastructure;
namespace projetTP.Models
{
    public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) { }
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    public ApplicationDbContext()
        {
        }

        // 3. NOUVEAU : Si l'outil de migration n'a pas d'options, il utilisera celle-ci
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Mets ici la même chaîne de connexion que dans ton appsettings.json
                optionsBuilder.UseMySql(
                    "Server=localhost;Port=3306;Database=CinemaDb;User=root;Password=NouveauMotDePasse123;",
                    new MySqlServerVersion(new Version(8, 0, 0))
                );
            }
        }    protected override void OnModelCreating(ModelBuilder mb)
    {
       var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
var genres = JsonSerializer.Deserialize<List<Genre>>(
File.ReadAllText(path),
new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
?? new List<Genre>();
mb.Entity<Genre>().HasData(genres);
var action = Guid.Parse("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285");
var ScienceFiction = Guid.Parse("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c");
mb.Entity<Movie>().HasData(
new Movie { Id = 1, Name = "Inception", GenreId = ScienceFiction, IsAvailable = true },
new Movie { Id = 2, Name = "Gladiator", GenreId = action, IsAvailable = true },

new Movie { Id = 3, Name = "Interstellar", GenreId = ScienceFiction, IsAvailable = true });
        
}

}}